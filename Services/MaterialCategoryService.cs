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
    public class MaterialCategoryService : IMaterialCategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MaterialCategoryService> _logger;

        public MaterialCategoryService(ApplicationDbContext context, ILogger<MaterialCategoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<MaterialCategory>> GetAllAsync()
        {
            return await _context.MaterialCategories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<MaterialCategory?> GetByIdAsync(int id)
        {
            return await _context.MaterialCategories
                .FirstOrDefaultAsync(c => c.MaterialCategoryId == id);
        }

        public async Task<MaterialCategory> CreateAsync(MaterialCategory category)
        {
            _context.MaterialCategories.Add(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Категория материалов создана: ID={Id}, Name={Name}", category.MaterialCategoryId, category.Name);
            return category;
        }

        public async Task<MaterialCategory> UpdateAsync(MaterialCategory category)
        {
            var existing = await _context.MaterialCategories.FindAsync(category.MaterialCategoryId);
            if (existing == null)
                throw new KeyNotFoundException($"Категория с ID {category.MaterialCategoryId} не найдена");

            existing.Name = category.Name;
            existing.Description = category.Description;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Категория материалов обновлена: ID={Id}", category.MaterialCategoryId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.MaterialCategories.FindAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Категория с ID {id} не найдена");

            _context.MaterialCategories.Remove(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Категория материалов удалена: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.MaterialCategories.AnyAsync(c => c.MaterialCategoryId == id);
        }

        // ============================================================
        // ПАГИНАЦИЯ + ПОИСК
        // ============================================================
        public async Task<(IEnumerable<MaterialCategory> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.MaterialCategories.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(c =>
                    EF.Functions.ILike(c.Name, $"%{s}%") ||
                    (c.Description != null && EF.Functions.ILike(c.Description, $"%{s}%")));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}