using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public class RoleService : IRoleService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<RoleService> _logger;

        public RoleService(ApplicationDbContext context, ILogger<RoleService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Role>> GetAllAsync()
        {
            return await _context.Roles
                .OrderBy(r => r.Name)
                .ToListAsync();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task<Role> CreateAsync(Role role)
        {
            if (await _context.Roles.AnyAsync(r => r.Name == role.Name))
                throw new InvalidOperationException($"Роль с именем '{role.Name}' уже существует");

            _context.Roles.Add(role);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Роль создана: ID={Id}, Name={Name}", role.RoleId, role.Name);
            return role;
        }

        public async Task<Role> UpdateAsync(Role role)
        {
            var existing = await _context.Roles.FindAsync(role.RoleId);
            if (existing == null)
                throw new KeyNotFoundException($"Роль с ID {role.RoleId} не найдена");

            if (existing.Name != role.Name && await _context.Roles.AnyAsync(r => r.Name == role.Name && r.RoleId != role.RoleId))
                throw new InvalidOperationException($"Роль с именем '{role.Name}' уже существует");

            existing.Name = role.Name;
            existing.Description = role.Description;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Роль обновлена: ID={Id}, Name={Name}", role.RoleId, role.Name);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var role = await _context.Roles.FindAsync(id);
            if (role == null)
                throw new KeyNotFoundException($"Роль с ID {id} не найдена");

            // Проверяем, есть ли аккаунты с этой ролью
            if (await _context.Accounts.AnyAsync(a => a.RoleId == id))
                throw new InvalidOperationException("Невозможно удалить роль, так как есть привязанные учётные записи");

            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Роль удалена: ID={Id}, Name={Name}", id, role.Name);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Roles.AnyAsync(r => r.RoleId == id);
        }

        public async Task<bool> IsNameTakenAsync(string name, int? excludeId = null)
        {
            var query = _context.Roles.Where(r => r.Name == name);
            if (excludeId.HasValue)
                query = query.Where(r => r.RoleId != excludeId.Value);
            return await query.AnyAsync();
        }
    }
}