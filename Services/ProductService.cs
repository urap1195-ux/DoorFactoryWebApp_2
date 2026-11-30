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
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(ApplicationDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Type)
                .Include(p => p.Unit)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Type)
                .Include(p => p.Unit)
                .Include(p => p.ProductMaterials)
                    .ThenInclude(pm => pm.MaterialVariant)
                .FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<Product> CreateAsync(Product product)
        {
            if (await _context.Products.AnyAsync(p => p.Article == product.Article))
                throw new InvalidOperationException($"Артикул '{product.Article}' уже существует");

            product.CreatedAt = DateTime.UtcNow;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Продукт создан: ID={Id}, Article={Article}", product.ProductId, product.Article);
            return product;
        }

        public async Task<Product> UpdateAsync(Product product)
        {
            var existing = await _context.Products.FindAsync(product.ProductId);
            if (existing == null)
                throw new KeyNotFoundException($"Продукт с ID {product.ProductId} не найден");

            if (existing.Article != product.Article && await _context.Products.AnyAsync(p => p.Article == product.Article && p.ProductId != product.ProductId))
                throw new InvalidOperationException($"Артикул '{product.Article}' уже существует");

            existing.Article = product.Article;
            existing.Name = product.Name;
            existing.ProductCategoryId = product.ProductCategoryId;
            existing.ProductTypeId = product.ProductTypeId;
            existing.UnitId = product.UnitId;
            existing.Price = product.Price;
            existing.Width = product.Width;
            existing.Height = product.Height;
            existing.Depth = product.Depth;
            existing.ParametersJson = product.ParametersJson;
            existing.Description = product.Description;
            existing.IsActive = product.IsActive;
            existing.ImagePath = product.ImagePath;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Продукт обновлён: ID={Id}", product.ProductId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                throw new KeyNotFoundException($"Продукт с ID {id} не найден");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Продукт удалён: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Products.AnyAsync(p => p.ProductId == id);
        }

        // Работа с материалами

        public async Task<ProductMaterial> AddMaterialAsync(int productId, int materialVariantId, decimal quantity, string? note)
        {
            var product = await _context.Products.FindAsync(productId);
            if (product == null)
                throw new KeyNotFoundException($"Продукт с ID {productId} не найден");

            var variant = await _context.MaterialVariants.FindAsync(materialVariantId);
            if (variant == null)
                throw new KeyNotFoundException($"Материал с ID {materialVariantId} не найден");

            if (await _context.ProductMaterials.AnyAsync(pm => pm.ProductId == productId && pm.MaterialVariantId == materialVariantId))
                throw new InvalidOperationException("Этот материал уже добавлен в состав продукции");

            var productMaterial = new ProductMaterial
            {
                ProductId = productId,
                MaterialVariantId = materialVariantId,
                Quantity = quantity,
                Note = note
            };

            _context.ProductMaterials.Add(productMaterial);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Материал добавлен в продукт: ProductId={ProductId}, MaterialId={MaterialVariantId}", productId, materialVariantId);
            return productMaterial;
        }

        public async Task RemoveMaterialAsync(int productMaterialId)
        {
            var productMaterial = await _context.ProductMaterials.FindAsync(productMaterialId);
            if (productMaterial == null)
                throw new KeyNotFoundException($"Запись состава с ID {productMaterialId} не найдена");

            _context.ProductMaterials.Remove(productMaterial);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Материал удалён из состава продукта: ProductMaterialId={ProductMaterialId}", productMaterialId);
        }

        public async Task<IEnumerable<ProductMaterial>> GetProductMaterialsAsync(int productId)
        {
            return await _context.ProductMaterials
                .Include(pm => pm.MaterialVariant)
                    .ThenInclude(mv => mv.MaterialType)
                .Where(pm => pm.ProductId == productId)
                .ToListAsync();
        }
    }
}