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
    public class MaterialTypeService : IMaterialTypeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaterialTypeService> _logger;

        public MaterialTypeService(ApplicationDbContext context, ILogger<MaterialTypeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MaterialType>> GetAllAsync()
        {
            return await _context.MaterialTypes
                .Include(m => m.Category)
                .Include(m => m.Unit)
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<MaterialType?> GetByIdAsync(int id)
        {
            return await _context.MaterialTypes
                .Include(m => m.Category)
                .Include(m => m.Unit)
                .FirstOrDefaultAsync(m => m.MaterialTypeId == id);
        }

        public async Task<MaterialType> CreateAsync(MaterialType materialType)
        {
            _context.MaterialTypes.Add(materialType);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Тип материала создан: ID={Id}, Name={Name}", materialType.MaterialTypeId, materialType.Name);
            return materialType;
        }

        public async Task<MaterialType> UpdateAsync(MaterialType materialType)
        {
            var existing = await _context.MaterialTypes.FindAsync(materialType.MaterialTypeId);
            if (existing == null)
                throw new KeyNotFoundException($"Тип материала с ID {materialType.MaterialTypeId} не найден");

            existing.Name = materialType.Name;
            existing.Description = materialType.Description;
            existing.MaterialCategoryId = materialType.MaterialCategoryId;
            existing.UnitId = materialType.UnitId;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Тип материала обновлён: ID={Id}", materialType.MaterialTypeId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var materialType = await _context.MaterialTypes.FindAsync(id);
            if (materialType == null)
                throw new KeyNotFoundException($"Тип материала с ID {id} не найден");

            _context.MaterialTypes.Remove(materialType);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Тип материала удалён: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.MaterialTypes.AnyAsync(m => m.MaterialTypeId == id);
        }

        public async Task<(IEnumerable<MaterialType> Items, int TotalCount)> GetPagedAsync(
    string? searchTerm = null,
    int? categoryId = null,
    int? unitId = null,
    int page = 1,
    int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.MaterialTypes
                .Include(m => m.Category)
                .Include(m => m.Unit)
                .AsQueryable();

            // Фильтр по строке поиска (название, описание, категория)
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(m =>
                    EF.Functions.ILike(m.Name, $"%{s}%") ||
                    (m.Description != null && EF.Functions.ILike(m.Description, $"%{s}%")) ||
                    (m.Category != null && EF.Functions.ILike(m.Category.Name, $"%{s}%")));
            }

            if (categoryId.HasValue && categoryId.Value > 0)
                query = query.Where(m => m.MaterialCategoryId == categoryId.Value);

            if (unitId.HasValue && unitId.Value > 0)
                query = query.Where(m => m.UnitId == unitId.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(m => m.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}