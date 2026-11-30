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
    public class ProductCategoryService : IProductCategoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductCategoryService> _logger;

        public ProductCategoryService(ApplicationDbContext context, ILogger<ProductCategoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductCategory>> GetAllAsync()
        {
            return await _context.ProductCategories
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<ProductCategory?> GetByIdAsync(int id)
        {
            return await _context.ProductCategories.FindAsync(id);
        }

        public async Task<ProductCategory> CreateAsync(ProductCategory category)
        {
            if (await _context.ProductCategories.AnyAsync(c => c.Name == category.Name))
                throw new InvalidOperationException($"Категория с именем '{category.Name}' уже существует");

            _context.ProductCategories.Add(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Категория продукции создана: ID={Id}, Name={Name}", category.ProductCategoryId, category.Name);
            return category;
        }

        public async Task<ProductCategory> UpdateAsync(ProductCategory category)
        {
            var existing = await _context.ProductCategories.FindAsync(category.ProductCategoryId);
            if (existing == null)
                throw new KeyNotFoundException($"Категория с ID {category.ProductCategoryId} не найдена");

            if (existing.Name != category.Name && await _context.ProductCategories.AnyAsync(c => c.Name == category.Name && c.ProductCategoryId != category.ProductCategoryId))
                throw new InvalidOperationException($"Категория с именем '{category.Name}' уже существует");

            existing.Name = category.Name;
            existing.Description = category.Description;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Категория продукции обновлена: ID={Id}", category.ProductCategoryId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.ProductCategories.FindAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Категория с ID {id} не найдена");

            _context.ProductCategories.Remove(category);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Категория продукции удалена: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ProductCategories.AnyAsync(c => c.ProductCategoryId == id);
        }
    }
}