using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public interface IAccountService
    {
        Task<IEnumerable<Account>> GetAllAsync();
        Task<Account?> GetByIdAsync(int id);
        Task<Account> CreateAsync(AccountEditViewModel model);
        Task<Account> UpdateAsync(AccountEditViewModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<bool> IsUsernameTakenAsync(string username, int? excludeAccountId = null);
    }
}