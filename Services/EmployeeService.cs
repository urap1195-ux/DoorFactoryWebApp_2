using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Utils;

namespace DoorFactoryWebApp.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EmployeeService> _logger;

        public EmployeeService(ApplicationDbContext context, ILogger<EmployeeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Employee>> GetAllAsync()
        {
            return await _context.Employees
                .Include(e => e.PersonalInfo)
                .Include(e => e.Account)
                    .ThenInclude(a => a.Role)
                .OrderByDescending(e => e.HireDate)
                .ToListAsync();
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.PersonalInfo)
                .Include(e => e.Account)
                    .ThenInclude(a => a.Role)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);
        }

        public async Task<Employee> CreateAsync(EmployeeCreateEditViewModel model)
        {
            var employee = new Employee
            {
                FullName = model.FullName,
                Position = model.Position,
                Phone = model.Phone,
                Email = model.Email,
                HireDate = model.HireDate,
                IsActive = model.IsActive
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            // Личная информация
            if (!string.IsNullOrEmpty(model.PassportSeries) ||
                !string.IsNullOrEmpty(model.PassportNumber) ||
                !string.IsNullOrEmpty(model.INN) ||
                !string.IsNullOrEmpty(model.SNILS) ||
                model.BirthDate.HasValue ||
                !string.IsNullOrEmpty(model.RegistrationAddress))
            {
                var personalInfo = new EmployeePersonalInfo
                {
                    EmployeeId = employee.EmployeeId,
                    PassportSeries = model.PassportSeries,
                    PassportNumber = model.PassportNumber,
                    PassportIssuedBy = model.PassportIssuedBy,
                    PassportIssueDate = model.PassportIssueDate,
                    PassportDepartmentCode = model.PassportDepartmentCode,
                    INN = model.INN,
                    SNILS = model.SNILS,
                    BirthDate = model.BirthDate,
                    BirthPlace = model.BirthPlace,
                    RegistrationAddress = model.RegistrationAddress,
                    Citizenship = model.Citizenship
                };
                _context.EmployeePersonalInfos.Add(personalInfo);
                await _context.SaveChangesAsync();
            }

            // Учётная запись, если назначена роль
            if (model.RoleId.HasValue)
            {
                // Проверяем, что роль существует
                var role = await _context.Roles.FindAsync(model.RoleId.Value);
                if (role == null)
                    throw new KeyNotFoundException($"Роль с ID {model.RoleId} не найдена");

                // Генерируем логин из ФИО
                var username = GenerateUsername(model.FullName);
                // Проверяем уникальность логина
                if (await _context.Accounts.AnyAsync(a => a.Username == username))
                    username = $"{username}{new Random().Next(100, 999)}";

                var account = new Account
                {
                    EmployeeId = employee.EmployeeId,
                    Username = username,
                    PasswordHash = PasswordHasher.HashPassword("password123"),
                    RoleId = model.RoleId.Value
                };
                _context.Accounts.Add(account);
                await _context.SaveChangesAsync();
                _logger.LogInformation("Учётная запись создана для сотрудника {EmployeeId} с ролью {RoleId}", employee.EmployeeId, model.RoleId);
            }

            _logger.LogInformation("Сотрудник создан: ID={EmployeeId}, Имя={FullName}", employee.EmployeeId, employee.FullName);
            return employee;
        }

        public async Task<Employee> UpdateAsync(EmployeeCreateEditViewModel model)
        {
            var employee = await _context.Employees
                .Include(e => e.PersonalInfo)
                .Include(e => e.Account)
                .FirstOrDefaultAsync(e => e.EmployeeId == model.EmployeeId);

            if (employee == null)
                throw new KeyNotFoundException($"Сотрудник с ID {model.EmployeeId} не найден");

            // Обновляем основные поля
            employee.FullName = model.FullName;
            employee.Position = model.Position;
            employee.Phone = model.Phone;
            employee.Email = model.Email;
            employee.HireDate = model.HireDate;
            employee.IsActive = model.IsActive;

            // Обновляем личную информацию
            if (employee.PersonalInfo == null)
            {
                if (!string.IsNullOrEmpty(model.PassportSeries) ||
                    !string.IsNullOrEmpty(model.PassportNumber) ||
                    !string.IsNullOrEmpty(model.INN) ||
                    !string.IsNullOrEmpty(model.SNILS) ||
                    model.BirthDate.HasValue ||
                    !string.IsNullOrEmpty(model.RegistrationAddress))
                {
                    employee.PersonalInfo = new EmployeePersonalInfo
                    {
                        EmployeeId = employee.EmployeeId,
                        PassportSeries = model.PassportSeries,
                        PassportNumber = model.PassportNumber,
                        PassportIssuedBy = model.PassportIssuedBy,
                        PassportIssueDate = model.PassportIssueDate,
                        PassportDepartmentCode = model.PassportDepartmentCode,
                        INN = model.INN,
                        SNILS = model.SNILS,
                        BirthDate = model.BirthDate,
                        BirthPlace = model.BirthPlace,
                        RegistrationAddress = model.RegistrationAddress,
                        Citizenship = model.Citizenship
                    };
                    _context.EmployeePersonalInfos.Add(employee.PersonalInfo);
                }
            }
            else
            {
                employee.PersonalInfo.PassportSeries = model.PassportSeries;
                employee.PersonalInfo.PassportNumber = model.PassportNumber;
                employee.PersonalInfo.PassportIssuedBy = model.PassportIssuedBy;
                employee.PersonalInfo.PassportIssueDate = model.PassportIssueDate;
                employee.PersonalInfo.PassportDepartmentCode = model.PassportDepartmentCode;
                employee.PersonalInfo.INN = model.INN;
                employee.PersonalInfo.SNILS = model.SNILS;
                employee.PersonalInfo.BirthDate = model.BirthDate;
                employee.PersonalInfo.BirthPlace = model.BirthPlace;
                employee.PersonalInfo.RegistrationAddress = model.RegistrationAddress;
                employee.PersonalInfo.Citizenship = model.Citizenship;
            }

            // Управление учётной записью
            if (model.RoleId.HasValue)
            {
                var role = await _context.Roles.FindAsync(model.RoleId.Value);
                if (role == null)
                    throw new KeyNotFoundException($"Роль с ID {model.RoleId} не найдена");

                if (employee.Account == null)
                {
                    // Создаём новую учётную запись
                    var username = GenerateUsername(model.FullName);
                    if (await _context.Accounts.AnyAsync(a => a.Username == username))
                        username = $"{username}{new Random().Next(100, 999)}";

                    var account = new Account
                    {
                        EmployeeId = employee.EmployeeId,
                        Username = username,
                        PasswordHash = PasswordHasher.HashPassword("password123"),
                        RoleId = model.RoleId.Value
                    };
                    _context.Accounts.Add(account);
                    _logger.LogInformation("Учётная запись создана для сотрудника {EmployeeId}", employee.EmployeeId);
                }
                else
                {
                    // Обновляем роль существующей учётной записи
                    if (employee.Account.RoleId != model.RoleId.Value)
                    {
                        employee.Account.RoleId = model.RoleId.Value;
                        _logger.LogInformation("Роль обновлена для сотрудника {EmployeeId} на RoleId={RoleId}", employee.EmployeeId, model.RoleId);
                    }
                }
            }
            else
            {
                // Если роль не выбрана, а учётная запись есть – удаляем её
                if (employee.Account != null)
                {
                    _context.Accounts.Remove(employee.Account);
                    _logger.LogInformation("Учётная запись удалена для сотрудника {EmployeeId}", employee.EmployeeId);
                }
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Сотрудник обновлён: ID={EmployeeId}", employee.EmployeeId);
            return employee;
        }

        public async Task DeleteAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                throw new KeyNotFoundException($"Сотрудник с ID {id} не найден");

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Сотрудник удалён: ID={EmployeeId}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.EmployeeId == id);
        }

        // Вспомогательный метод для генерации логина
        private string GenerateUsername(string fullName)
        {
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return (parts[0] + parts[1]).ToLower();
            return fullName.ToLower().Replace(" ", "");
        }
    }
}