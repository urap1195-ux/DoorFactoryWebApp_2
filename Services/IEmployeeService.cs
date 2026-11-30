using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();
        Task<Employee?> GetByIdAsync(int id);
        Task<Employee> CreateAsync(EmployeeCreateEditViewModel model);
        Task<Employee> UpdateAsync(EmployeeCreateEditViewModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}