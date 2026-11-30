using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Services
{
    public class MaterialMovementService : IMaterialMovementService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaterialMovementService> _logger;

        public MaterialMovementService(ApplicationDbContext context, ILogger<MaterialMovementService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MaterialMovement>> GetAllAsync()
        {
            return await _context.MaterialMovements
                .Include(m => m.MaterialVariant)
                    .ThenInclude(v => v.MaterialType)
                .Include(m => m.Manufacturer)
                .Include(m => m.ReceivedBy)
                .Include(m => m.ReleasedBy)
                .Include(m => m.RequestedBy)
                .OrderByDescending(m => m.MovementDate)
                .ToListAsync();
        }

        public async Task<MaterialMovement?> GetByIdAsync(int id)
        {
            return await _context.MaterialMovements
                .Include(m => m.MaterialVariant)
                .Include(m => m.Manufacturer)
                .Include(m => m.ReceivedBy)
                .Include(m => m.ReleasedBy)
                .Include(m => m.RequestedBy)
                .FirstOrDefaultAsync(m => m.MaterialMovementId == id);
        }

        public async Task<MaterialMovement> CreateAsync(MaterialMovementCreateViewModel model)
        {
            // 1. Определяем MaterialVariantId
            int materialVariantId;
            MaterialVariant variant = null;

            if (model.IsNewMaterial)
            {
                // Проверяем, существует ли артикул
                var existingVariant = await _context.MaterialVariants
                    .FirstOrDefaultAsync(v => v.Article != null && v.Article.ToLower() == model.NewArticle.ToLower());

                if (existingVariant != null)
                {
                    // Артикул найден – используем существующий материал
                    materialVariantId = existingVariant.MaterialVariantId;
                    variant = existingVariant;
                    // (Логика подстановки данных на клиенте уже сделана, здесь просто используем найденный)
                }
                else
                {
                    // Создаём новый материал
                    // Проверяем обязательные поля для нового материала
                    if (string.IsNullOrWhiteSpace(model.NewName))
                        throw new ArgumentException("Наименование материала обязательно");
                    if (model.NewMaterialTypeId == null)
                        throw new ArgumentException("Тип материала обязателен");
                    if (model.NewPrice == null)
                        throw new ArgumentException("Цена за единицу обязательна");

                    var newVariant = new MaterialVariant
                    {
                        Name = model.NewName,
                        Article = model.NewArticle,
                        MaterialTypeId = model.NewMaterialTypeId.Value,
                        SupplierId = model.NewSupplierId,
                        ManufacturerId = model.NewManufacturerId,
                        WarehouseSectionId = model.NewWarehouseSectionId,
                        Price = model.NewPrice.Value,
                        Specification = model.NewSpecification,
                        MinStockQuantity = model.NewMinStockQuantity,
                        StorageLocation = model.NewStorageLocation,
                        Notes = model.NewNotes,
                        StockQuantity = 0, // пока 0, увеличим через движение
                        TotalCost = 0
                    };

                    _context.MaterialVariants.Add(newVariant);
                    await _context.SaveChangesAsync();

                    materialVariantId = newVariant.MaterialVariantId;
                    variant = newVariant;
                }
            }
            else
            {
                // Режим существующего материала
                if (model.MaterialVariantId == null)
                    throw new ArgumentException("Выберите материал");

                materialVariantId = model.MaterialVariantId.Value;
                variant = await _context.MaterialVariants.FindAsync(materialVariantId);
                if (variant == null)
                    throw new KeyNotFoundException($"Материал с ID {materialVariantId} не найден");
            }

            // 2. Создаём движение
            var movement = new MaterialMovement
            {
                MaterialVariantId = materialVariantId,
                MovementType = model.MovementType,
                Quantity = model.Quantity,
                MovementDate = model.MovementDate ?? DateTime.UtcNow,
                ManufacturerId = model.ManufacturerId,
                ReceivedByEmployeeId = model.ReceivedByEmployeeId,
                ReleasedByEmployeeId = model.ReleasedByEmployeeId,
                RequestedByEmployeeId = model.RequestedByEmployeeId,
                Notes = model.Notes,
                UnitPrice = model.UnitPrice ?? variant.Price,
                TotalCost = model.TotalCost ?? (model.UnitPrice ?? variant.Price) * model.Quantity,
                IsNewMaterial = model.IsNewMaterial // сохраняем флаг
            };

            // 3. Обновляем остатки материала
            switch (movement.MovementType)
            {
                case MovementType.Receipt:
                    variant.StockQuantity += movement.Quantity;
                    variant.TotalCost += movement.TotalCost.Value;
                    break;
                case MovementType.WriteOff:
                    if (variant.StockQuantity < movement.Quantity)
                        throw new InvalidOperationException($"Недостаточно материала на складе. Остаток: {variant.StockQuantity}, запрошено: {movement.Quantity}");
                    variant.StockQuantity -= movement.Quantity;
                    variant.TotalCost -= movement.TotalCost.Value;
                    break;
                case MovementType.Adjustment:
                    if (movement.Quantity < 0)
                        throw new ArgumentException("Количество для корректировки должно быть неотрицательным");
                    variant.StockQuantity = movement.Quantity;
                    variant.TotalCost = movement.TotalCost ?? 0;
                    break;
                default:
                    throw new ArgumentException("Неизвестный тип движения");
            }

            // 4. Сохраняем движение
            _context.MaterialMovements.Add(movement);
            await _context.SaveChangesAsync();

            // 5. Если создали новый материал, связываем его с движением
            if (model.IsNewMaterial && variant.CreatedFromMovementId == null)
            {
                variant.CreatedFromMovementId = movement.MaterialMovementId;
                await _context.SaveChangesAsync();
            }

            _logger.LogInformation("Движение материала создано: ID={Id}, Type={Type}, Variant={VariantId}, Quantity={Quantity}",
                movement.MaterialMovementId, movement.MovementType, movement.MaterialVariantId, movement.Quantity);

            return movement;
        }

        public async Task DeleteAsync(int id)
        {
            var movement = await _context.MaterialMovements.FindAsync(id);
            if (movement == null)
                throw new KeyNotFoundException($"Движение с ID {id} не найдено");

            _context.MaterialMovements.Remove(movement);
            await _context.SaveChangesAsync();
            _logger.LogWarning("Движение материала удалено: ID={Id}. Остаток не восстановлен!", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.MaterialMovements.AnyAsync(m => m.MaterialMovementId == id);
        }

        public async Task<decimal> GetCurrentStockAsync(int materialVariantId)
        {
            var variant = await _context.MaterialVariants.FindAsync(materialVariantId);
            if (variant == null)
                throw new KeyNotFoundException($"Материал с ID {materialVariantId} не найден");
            return variant.StockQuantity;
        }

        // ============================================================
        // ПАГИНАЦИЯ + ФИЛЬТРЫ
        // ============================================================
        public async Task<(IEnumerable<MaterialMovement> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            MovementType? movementType = null,
            int? materialVariantId = null,
            int? manufacturerId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            int page = 1,
            int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.MaterialMovements
                .Include(m => m.MaterialVariant)
                    .ThenInclude(v => v.MaterialType)
                .Include(m => m.Manufacturer)
                .Include(m => m.ReceivedBy)
                .Include(m => m.ReleasedBy)
                .Include(m => m.RequestedBy)
                .AsQueryable();

            // Поиск по названию материала, артикулу, примечанию, изготовителю
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(m =>
                    (m.MaterialVariant != null && EF.Functions.ILike(m.MaterialVariant.Name, $"%{s}%")) ||
                    (m.MaterialVariant != null && m.MaterialVariant.Article != null
                        && EF.Functions.ILike(m.MaterialVariant.Article, $"%{s}%")) ||
                    (m.Notes != null && EF.Functions.ILike(m.Notes, $"%{s}%")) ||
                    (m.Manufacturer != null && EF.Functions.ILike(m.Manufacturer.Name, $"%{s}%")));
            }

            if (movementType.HasValue)
                query = query.Where(m => m.MovementType == movementType.Value);

            if (materialVariantId.HasValue && materialVariantId.Value > 0)
                query = query.Where(m => m.MaterialVariantId == materialVariantId.Value);

            if (manufacturerId.HasValue && manufacturerId.Value > 0)
                query = query.Where(m => m.ManufacturerId == manufacturerId.Value);

            if (dateFrom.HasValue)
                query = query.Where(m => m.MovementDate >= dateFrom.Value);

            if (dateTo.HasValue)
            {
                // Включаем весь день "по"
                var toInclusive = dateTo.Value.Date.AddDays(1).AddSeconds(-1);
                query = query.Where(m => m.MovementDate <= toInclusive);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(m => m.MovementDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}