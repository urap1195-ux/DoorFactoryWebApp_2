using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IMaterialVariantService
    {
        Task<IEnumerable<MaterialVariant>> GetAllAsync();
        Task<MaterialVariant?> GetByIdAsync(int id);
        Task<MaterialVariant> CreateAsync(MaterialVariant variant);
        Task<MaterialVariant> UpdateAsync(MaterialVariant variant);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<MaterialVariant?> GetByArticleAsync(string article);

        // НОВОЕ: пагинация + фильтры
        Task<(IEnumerable<MaterialVariant> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            int? warehouseSectionId = null,
            int page = 1,
            int pageSize = 20);
    }
}