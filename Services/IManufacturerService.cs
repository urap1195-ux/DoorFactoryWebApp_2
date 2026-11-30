using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IManufacturerService
    {
        Task<IEnumerable<Manufacturer>> GetAllAsync();
        Task<Manufacturer?> GetByIdAsync(int id);
        Task<Manufacturer> CreateAsync(Manufacturer manufacturer);
        Task<Manufacturer> UpdateAsync(Manufacturer manufacturer);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);

        // НОВОЕ: пагинация + поиск
        Task<(IEnumerable<Manufacturer> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 20);
    }
}