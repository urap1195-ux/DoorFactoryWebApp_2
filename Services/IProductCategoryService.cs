using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IProductCategoryService
    {
        Task<IEnumerable<ProductCategory>> GetAllAsync();
        Task<ProductCategory?> GetByIdAsync(int id);
        Task<ProductCategory> CreateAsync(ProductCategory category);
        Task<ProductCategory> UpdateAsync(ProductCategory category);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}