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
    public class WarehouseSectionService : IWarehouseSectionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<WarehouseSectionService> _logger;

        public WarehouseSectionService(ApplicationDbContext context, ILogger<WarehouseSectionService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<WarehouseSection>> GetAllAsync()
        {
            return await _context.WarehouseSections
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<WarehouseSection?> GetByIdAsync(int id)
        {
            return await _context.WarehouseSections
                .FirstOrDefaultAsync(s => s.WarehouseSectionId == id);
        }

        public async Task<WarehouseSection> CreateAsync(WarehouseSection section)
        {
            _context.WarehouseSections.Add(section);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Секция склада создана: ID={Id}, Name={Name}", section.WarehouseSectionId, section.Name);
            return section;
        }

        public async Task<WarehouseSection> UpdateAsync(WarehouseSection section)
        {
            var existing = await _context.WarehouseSections.FindAsync(section.WarehouseSectionId);
            if (existing == null)
                throw new KeyNotFoundException($"Секция склада с ID {section.WarehouseSectionId} не найдена");

            existing.Name = section.Name;
            existing.Description = section.Description;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Секция склада обновлена: ID={Id}", section.WarehouseSectionId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var section = await _context.WarehouseSections.FindAsync(id);
            if (section == null)
                throw new KeyNotFoundException($"Секция склада с ID {id} не найдена");

            _context.WarehouseSections.Remove(section);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Секция склада удалена: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.WarehouseSections.AnyAsync(s => s.WarehouseSectionId == id);
        }
    }
}