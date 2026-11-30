using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IProductService
    {
        // CRUD
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<Product> UpdateAsync(Product product);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        // Управление материалами
        Task<ProductMaterial> AddMaterialAsync(int productId, int materialVariantId, decimal quantity, string? note);
        Task RemoveMaterialAsync(int productMaterialId);
        Task<IEnumerable<ProductMaterial>> GetProductMaterialsAsync(int productId);
    }
}