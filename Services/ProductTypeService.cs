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
    public class ProductTypeService : IProductTypeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductTypeService> _logger;

        public ProductTypeService(ApplicationDbContext context, ILogger<ProductTypeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<ProductType>> GetAllAsync()
        {
            return await _context.ProductTypes
                .Include(pt => pt.Category)
                .OrderBy(pt => pt.Category.Name)
                .ThenBy(pt => pt.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProductType>> GetByCategoryAsync(int categoryId)
        {
            return await _context.ProductTypes
                .Where(pt => pt.ProductCategoryId == categoryId)
                .OrderBy(pt => pt.Name)
                .ToListAsync();
        }

        public async Task<ProductType?> GetByIdAsync(int id)
        {
            return await _context.ProductTypes
                .Include(pt => pt.Category)
                .FirstOrDefaultAsync(pt => pt.ProductTypeId == id);
        }

        public async Task<ProductType> CreateAsync(ProductType type)
        {
            if (await _context.ProductTypes.AnyAsync(pt => pt.ProductCategoryId == type.ProductCategoryId && pt.Name == type.Name))
                throw new InvalidOperationException($"Тип с названием '{type.Name}' уже существует в данной категории");

            _context.ProductTypes.Add(type);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Тип продукции создан: ID={Id}, Name={Name}, Category={CategoryId}", type.ProductTypeId, type.Name, type.ProductCategoryId);
            return type;
        }

        public async Task<ProductType> UpdateAsync(ProductType type)
        {
            var existing = await _context.ProductTypes.FindAsync(type.ProductTypeId);
            if (existing == null)
                throw new KeyNotFoundException($"Тип с ID {type.ProductTypeId} не найден");

            if ((existing.ProductCategoryId != type.ProductCategoryId || existing.Name != type.Name) &&
                await _context.ProductTypes.AnyAsync(pt => pt.ProductCategoryId == type.ProductCategoryId && pt.Name == type.Name && pt.ProductTypeId != type.ProductTypeId))
                throw new InvalidOperationException($"Тип с названием '{type.Name}' уже существует в данной категории");

            existing.Name = type.Name;
            existing.Description = type.Description;
            existing.ProductCategoryId = type.ProductCategoryId;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Тип продукции обновлён: ID={Id}", type.ProductTypeId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var type = await _context.ProductTypes.FindAsync(id);
            if (type == null)
                throw new KeyNotFoundException($"Тип с ID {id} не найден");

            _context.ProductTypes.Remove(type);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Тип продукции удалён: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.ProductTypes.AnyAsync(pt => pt.ProductTypeId == id);
        }
    }
}