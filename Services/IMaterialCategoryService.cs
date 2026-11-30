using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IMaterialCategoryService
    {
        Task<IEnumerable<MaterialCategory>> GetAllAsync();
        Task<MaterialCategory?> GetByIdAsync(int id);
        Task<MaterialCategory> CreateAsync(MaterialCategory category);
        Task<MaterialCategory> UpdateAsync(MaterialCategory category);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        // НОВОЕ: пагинация + поиск
        Task<(IEnumerable<MaterialCategory> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 20);
    }
}