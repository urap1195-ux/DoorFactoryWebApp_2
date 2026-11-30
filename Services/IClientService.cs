using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public interface IClientService
    {
        Task<IEnumerable<Client>> GetAllAsync();
        Task<Client?> GetByIdAsync(int id);
        Task<Client> CreateAsync(ClientCreateEditViewModel model);
        Task<Client> UpdateAsync(ClientCreateEditViewModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}