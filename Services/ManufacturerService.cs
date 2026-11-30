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
    public class ManufacturerService : IManufacturerService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ManufacturerService> _logger;

        public ManufacturerService(ApplicationDbContext context, ILogger<ManufacturerService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Manufacturer>> GetAllAsync()
        {
            return await _context.Manufacturers
                .OrderBy(m => m.Name)
                .ToListAsync();
        }

        public async Task<Manufacturer?> GetByIdAsync(int id)
        {
            return await _context.Manufacturers.FindAsync(id);
        }

        public async Task<Manufacturer> CreateAsync(Manufacturer manufacturer)
        {
            if (await _context.Manufacturers.AnyAsync(m => m.Name == manufacturer.Name))
                throw new InvalidOperationException($"Изготовитель с именем '{manufacturer.Name}' уже существует");

            _context.Manufacturers.Add(manufacturer);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Изготовитель создан: ID={Id}, Name={Name}", manufacturer.ManufacturerId, manufacturer.Name);
            return manufacturer;
        }

        public async Task<Manufacturer> UpdateAsync(Manufacturer manufacturer)
        {
            var existing = await _context.Manufacturers.FindAsync(manufacturer.ManufacturerId);
            if (existing == null)
                throw new KeyNotFoundException($"Изготовитель с ID {manufacturer.ManufacturerId} не найден");

            if (existing.Name != manufacturer.Name && await _context.Manufacturers.AnyAsync(m => m.Name == manufacturer.Name && m.ManufacturerId != manufacturer.ManufacturerId))
                throw new InvalidOperationException($"Изготовитель с именем '{manufacturer.Name}' уже существует");

            existing.Name = manufacturer.Name;
            existing.Description = manufacturer.Description;
            existing.Country = manufacturer.Country;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Изготовитель обновлён: ID={Id}", manufacturer.ManufacturerId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var manufacturer = await _context.Manufacturers.FindAsync(id);
            if (manufacturer == null)
                throw new KeyNotFoundException($"Изготовитель с ID {id} не найден");

            _context.Manufacturers.Remove(manufacturer);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Изготовитель удалён: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Manufacturers.AnyAsync(m => m.ManufacturerId == id);
        }

        // ============================================================
        // ПАГИНАЦИЯ + ПОИСК
        // ============================================================
        public async Task<(IEnumerable<Manufacturer> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.Manufacturers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(m =>
                    EF.Functions.ILike(m.Name, $"%{s}%") ||
                    (m.Country != null && EF.Functions.ILike(m.Country, $"%{s}%")) ||
                    (m.Description != null && EF.Functions.ILike(m.Description, $"%{s}%")));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(m => m.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}