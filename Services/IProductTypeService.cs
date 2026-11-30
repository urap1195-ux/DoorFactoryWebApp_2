using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IProductTypeService
    {
        Task<IEnumerable<ProductType>> GetAllAsync();
        Task<IEnumerable<ProductType>> GetByCategoryAsync(int categoryId);
        Task<ProductType?> GetByIdAsync(int id);
        Task<ProductType> CreateAsync(ProductType type);
        Task<ProductType> UpdateAsync(ProductType type);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}