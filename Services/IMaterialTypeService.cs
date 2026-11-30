using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IMaterialTypeService
    {
        Task<IEnumerable<MaterialType>> GetAllAsync();
        Task<MaterialType?> GetByIdAsync(int id);
        Task<MaterialType> CreateAsync(MaterialType materialType);
        Task<MaterialType> UpdateAsync(MaterialType materialType);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<(IEnumerable<MaterialType> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int? categoryId = null,
            int? unitId = null,
            int page = 1,
            int pageSize = 20);
    }
}