using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public class MaterialVariantService : IMaterialVariantService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaterialVariantService> _logger;

        public MaterialVariantService(ApplicationDbContext context, ILogger<MaterialVariantService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MaterialVariant>> GetAllAsync()
        {
            return await _context.MaterialVariants
                .Include(v => v.MaterialType)
                    .ThenInclude(mt => mt.Category)
                .Include(v => v.MaterialType)
                    .ThenInclude(mt => mt.Unit)
                .Include(v => v.Supplier)
                .Include(v => v.Manufacturer)
                .Include(v => v.WarehouseSection)
                .OrderBy(v => v.Name)
                .ToListAsync();
        }

        public async Task<MaterialVariant?> GetByIdAsync(int id)
        {
            return await _context.MaterialVariants
                .Include(v => v.MaterialType)
                    .ThenInclude(mt => mt.Category)
                .Include(v => v.MaterialType)
                    .ThenInclude(mt => mt.Unit)
                .Include(v => v.Supplier)
                .Include(v => v.Manufacturer)
                .Include(v => v.WarehouseSection)
                .FirstOrDefaultAsync(v => v.MaterialVariantId == id);
        }

        public async Task<MaterialVariant> CreateAsync(MaterialVariant variant)
        {
            if (variant.TotalCost == 0 && variant.StockQuantity > 0)
                variant.TotalCost = variant.Price * variant.StockQuantity;

            _context.MaterialVariants.Add(variant);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Вариант материала создан: ID={Id}, Name={Name}", variant.MaterialVariantId, variant.Name);
            return variant;
        }

        public async Task<MaterialVariant> UpdateAsync(MaterialVariant variant)
        {
            var existing = await _context.MaterialVariants.FindAsync(variant.MaterialVariantId);
            if (existing == null)
                throw new KeyNotFoundException($"Вариант материала с ID {variant.MaterialVariantId} не найден");

            existing.Name = variant.Name;
            existing.Article = variant.Article;
            existing.Specification = variant.Specification;
            existing.PropertiesJson = variant.PropertiesJson;
            existing.Price = variant.Price;
            existing.StockQuantity = variant.StockQuantity;
            existing.TotalCost = variant.TotalCost == 0 && variant.StockQuantity > 0
                ? variant.Price * variant.StockQuantity
                : variant.TotalCost;
            existing.MinStockQuantity = variant.MinStockQuantity;
            existing.StorageLocation = variant.StorageLocation;
            existing.Notes = variant.Notes;
            existing.MaterialTypeId = variant.MaterialTypeId;
            existing.SupplierId = variant.SupplierId;
            existing.ManufacturerId = variant.ManufacturerId;
            existing.WarehouseSectionId = variant.WarehouseSectionId;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Вариант материала обновлён: ID={Id}", variant.MaterialVariantId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var variant = await _context.MaterialVariants.FindAsync(id);
            if (variant == null)
                throw new KeyNotFoundException($"Вариант материала с ID {id} не найден");

            _context.MaterialVariants.Remove(variant);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Вариант материала удалён: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.MaterialVariants.AnyAsync(v => v.MaterialVariantId == id);
        }

        public async Task<MaterialVariant?> GetByArticleAsync(string article)
        {
            if (string.IsNullOrWhiteSpace(article))
                return null;

            return await _context.MaterialVariants
                .Include(v => v.MaterialType)
                .Include(v => v.Supplier)
                .Include(v => v.Manufacturer)
                .Include(v => v.WarehouseSection)
                .FirstOrDefaultAsync(v => v.Article != null && v.Article.ToLower() == article.ToLower());
        }

        // ============================================================
        // ПАГИНАЦИЯ + ФИЛЬТРЫ
        // ============================================================
        public async Task<(IEnumerable<MaterialVariant> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            int? warehouseSectionId = null,
            int page = 1,
            int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.MaterialVariants
                .Include(v => v.MaterialType)
                    .ThenInclude(mt => mt.Category)
                .Include(v => v.MaterialType)
                    .ThenInclude(mt => mt.Unit)
                .Include(v => v.Supplier)
                .Include(v => v.Manufacturer)
                .Include(v => v.WarehouseSection)
                .AsQueryable();

            // Поиск по названию, артикулу, спецификации, типу, категории
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(v =>
                    EF.Functions.ILike(v.Name, $"%{s}%") ||
                    (v.Article != null && EF.Functions.ILike(v.Article, $"%{s}%")) ||
                    (v.Specification != null && EF.Functions.ILike(v.Specification, $"%{s}%")) ||
                    (v.MaterialType != null && EF.Functions.ILike(v.MaterialType.Name, $"%{s}%")) ||
                    (v.MaterialType != null && v.MaterialType.Category != null
                        && EF.Functions.ILike(v.MaterialType.Category.Name, $"%{s}%")));
            }

            if (materialTypeId.HasValue && materialTypeId.Value > 0)
                query = query.Where(v => v.MaterialTypeId == materialTypeId.Value);

            if (supplierId.HasValue && supplierId.Value > 0)
                query = query.Where(v => v.SupplierId == supplierId.Value);

            if (manufacturerId.HasValue && manufacturerId.Value > 0)
                query = query.Where(v => v.ManufacturerId == manufacturerId.Value);

            if (warehouseSectionId.HasValue && warehouseSectionId.Value > 0)
                query = query.Where(v => v.WarehouseSectionId == warehouseSectionId.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(v => v.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}