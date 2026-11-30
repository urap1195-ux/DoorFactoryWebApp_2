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
    public class SupplierService : ISupplierService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SupplierService> _logger;

        public SupplierService(ApplicationDbContext context, ILogger<SupplierService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .FirstOrDefaultAsync(s => s.SupplierId == id);
        }

        public async Task<Supplier> CreateAsync(Supplier supplier)
        {
            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Поставщик создан: ID={Id}, Name={Name}", supplier.SupplierId, supplier.Name);
            return supplier;
        }

        public async Task<Supplier> UpdateAsync(Supplier supplier)
        {
            var existing = await _context.Suppliers.FindAsync(supplier.SupplierId);
            if (existing == null)
                throw new KeyNotFoundException($"Поставщик с ID {supplier.SupplierId} не найден");

            existing.Name = supplier.Name;
            existing.ContactPerson = supplier.ContactPerson;
            existing.Phone = supplier.Phone;
            existing.Email = supplier.Email;
            existing.Address = supplier.Address;
            existing.Notes = supplier.Notes;

            await _context.SaveChangesAsync();
            _logger.LogInformation("Поставщик обновлён: ID={Id}", supplier.SupplierId);
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
                throw new KeyNotFoundException($"Поставщик с ID {id} не найден");

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();
            _logger.LogInformation("Поставщик удалён: ID={Id}", id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Suppliers.AnyAsync(s => s.SupplierId == id);
        }

        // ============================================================
        // ПАГИНАЦИЯ + ПОИСК
        // ============================================================
        public async Task<(IEnumerable<Supplier> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 20;

            var query = _context.Suppliers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(x =>
                    EF.Functions.ILike(x.Name, $"%{s}%") ||
                    (x.ContactPerson != null && EF.Functions.ILike(x.ContactPerson, $"%{s}%")) ||
                    (x.Phone != null && EF.Functions.ILike(x.Phone, $"%{s}%")) ||
                    (x.Email != null && EF.Functions.ILike(x.Email, $"%{s}%")) ||
                    (x.Address != null && EF.Functions.ILike(x.Address, $"%{s}%")));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(s => s.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}