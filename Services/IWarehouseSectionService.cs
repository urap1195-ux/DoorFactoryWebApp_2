using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IWarehouseSectionService
    {
        Task<IEnumerable<WarehouseSection>> GetAllAsync();
        Task<WarehouseSection?> GetByIdAsync(int id);
        Task<WarehouseSection> CreateAsync(WarehouseSection section);
        Task<WarehouseSection> UpdateAsync(WarehouseSection section);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}