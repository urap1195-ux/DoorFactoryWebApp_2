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
    public class AccountService : IAccountService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AccountService> _logger;

        public AccountService(ApplicationDbContext context, ILogger<AccountService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Account>> GetAllAsync()
        {
            return await _context.Accounts
                .Include(a => a.Employee)
                .Include(a => a.Role)
                .OrderBy(a => a.Username)
                .ToListAsync();
        }

        public async Task<Account?> GetByIdAsync(int id)
        {
            return await _context.Accounts
                .Include(a => a.Employee)
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.AccountId == id);
        }

        public async Task<Account> CreateAsync(AccountEditViewModel model)
        {
            // Проверяем сотрудника
            var employee = await _context.Employees.FindAsync(model.EmployeeId);
            if (employee == null)
                throw new KeyNotFoundException($"Сотрудник с ID {model.EmployeeId} не найден");

            // Проверяем, что у сотрудника ещё нет учётной записи
            if (await _context.Accounts.AnyAsync(a => a.EmployeeId == model.EmployeeId))
                throw new InvalidOperationException("У этого сотрудника уже есть учётная запись");

            // Проверяем уникальность логина
            if (await _context.Accounts.AnyAsync(a => a.Username == model.Username))
                throw new InvalidOperationException($"Логин '{model.Username}' уже занят");

            // Проверяем, что роль существует
            var role = await _context.Roles.FindAsync(model.RoleId);
            if (role == null)
                throw new KeyNotFoundException($"Роль с ID {model.RoleId} не найдена");

            var account = new Account
            {
                EmployeeId = model.EmployeeId,
                Username = model.Username,
                PasswordHash = PasswordHasher.HashPassword(model.Password ?? "password123"),
                RoleId = model.RoleId
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Учётная запись создана: Username={Username}, Role={RoleName}", account.Username, role.Name);
            return account;
        }

        public async Task<Account> UpdateAsync(AccountEditViewModel model)
        {
            var account = await _context.Accounts
                .Include(a => a.Employee)
                .Include(a => a.Role)
                .FirstOrDefaultAsync(a => a.AccountId == model.AccountId);

            if (account == null)
                throw new KeyNotFoundException($"Учётная запись с ID {model.AccountId} не найдена");

            // Проверяем уникальность логина (если изменился)
            if (account.Username != model.Username)
            {
                if (await _context.Accounts.AnyAsync(a => a.Username == model.Username && a.AccountId != model.AccountId))
                    throw new InvalidOperationException($"Логин '{model.Username}' уже занят");
                account.Username = model.Username;
            }

            // Проверяем, что роль существует
            var role = await _context.Roles.FindAsync(model.RoleId);
            if (role == null)
                throw new KeyNotFoundException($"Роль с ID {model.RoleId} не найдена");
            account.RoleId = model.RoleId;

            // Смена пароля (если указан новый)
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                account.PasswordHash = PasswordHasher.HashPassword(model.Password);
                _logger.LogInformation("Пароль обновлён для пользователя {Username}", account.Username);
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Учётная запись обновлена: Username={Username}, Role={RoleName}", account.Username, role.Name);
            return account;
        }

        public async Task DeleteAsync(int id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
                throw new KeyNotFoundException($"Учётная запись с ID {id} не найдена");

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Учётная запись удалена: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Accounts.AnyAsync(a => a.AccountId == id);
        }

        public async Task<bool> IsUsernameTakenAsync(string username, int? excludeAccountId = null)
        {
            var query = _context.Accounts.Where(a => a.Username == username);
            if (excludeAccountId.HasValue)
                query = query.Where(a => a.AccountId != excludeAccountId.Value);
            return await query.AnyAsync();
        }
    }
}