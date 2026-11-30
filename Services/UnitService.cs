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
    public class UnitService : IUnitService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UnitService> _logger;

        public UnitService(ApplicationDbContext context, ILogger<UnitService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Unit>> GetAllAsync()
        {
            return await _context.Units
                .OrderBy(u => u.Name)
                .ToListAsync();
        }

        public async Task<Unit?> GetByIdAsync(int id)
        {
            return await _context.Units.FirstOrDefaultAsync(u => u.UnitId == id);
        }

        public async Task<Unit> CreateAsync(Unit unit)
        {
            _context.Units.Add(unit);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Единица измерения создана: ID={Id}, Name={Name}", unit.UnitId, unit.Name);
            return unit;
        }

        public async Task<Unit> UpdateAsync(Unit unit)
        {
            var existing = await _context.Units.FindAsync(unit.UnitId);
            if (existing == null)
                throw new KeyNotFoundException($"Единица измерения с ID {unit.UnitId} не найдена");

            existing.Name = unit.Name;
            existing.ShortName = unit.ShortName;
            existing.Description = unit.Description;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Единица измерения обновлена: ID={Id}", unit.UnitId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var unit = await _context.Units.FindAsync(id);
            if (unit == null)
                throw new KeyNotFoundException($"Единица измерения с ID {id} не найдена");

            _context.Units.Remove(unit);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Единица измерения удалена: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Units.AnyAsync(u => u.UnitId == id);
        }
    }
}