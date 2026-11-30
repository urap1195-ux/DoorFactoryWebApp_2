using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============================================================
        // ОСНОВНОЙ МЕТОД ОТЧЁТА
        // ============================================================
        public async Task<IEnumerable<StockReportViewModel>> GetStockReportAsync(
            int? warehouseSectionId = null,
            int? materialCategoryId = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            string? searchTerm = null,
            string? stockStatus = null)
        {
            var query = BuildBaseQuery(
                warehouseSectionId, materialCategoryId, materialTypeId,
                supplierId, manufacturerId, searchTerm);

            var result = await query
                .Select(v => new StockReportViewModel
                {
                    MaterialVariantId = v.MaterialVariantId,
                    Name = v.Name,
                    Article = v.Article,
                    Specification = v.Specification,
                    MaterialTypeName = v.MaterialType != null ? v.MaterialType.Name : null,
                    CategoryName = v.MaterialType != null && v.MaterialType.Category != null
                        ? v.MaterialType.Category.Name : null,
                    WarehouseSectionName = v.WarehouseSection != null
                        ? v.WarehouseSection.Name : null,
                    SupplierName = v.Supplier != null ? v.Supplier.Name : null,
                    ManufacturerName = v.Manufacturer != null ? v.Manufacturer.Name : null,
                    StockQuantity = v.StockQuantity,
                    MinStockQuantity = v.MinStockQuantity,
                    Price = v.Price,
                    TotalCost = v.TotalCost,
                    UnitShortName = v.MaterialType != null && v.MaterialType.Unit != null
                        ? v.MaterialType.Unit.ShortName : null
                })
                .ToListAsync();

            // Фильтр по статусу — в памяти (после загрузки)
            if (!string.IsNullOrWhiteSpace(stockStatus))
            {
                result = stockStatus.ToLowerInvariant() switch
                {
                    "critical" => result
                        .Where(r => r.MinStockQuantity.HasValue
                                    && r.StockQuantity < r.MinStockQuantity.Value)
                        .ToList(),

                    "warning" => result
                        .Where(r => r.MinStockQuantity.HasValue
                                    && r.StockQuantity == r.MinStockQuantity.Value)
                        .ToList(),

                    "problem" => result
                        .Where(r => r.MinStockQuantity.HasValue
                                    && r.StockQuantity <= r.MinStockQuantity.Value)
                        .ToList(),

                    "ok" => result
                        .Where(r => !r.MinStockQuantity.HasValue
                                    || r.StockQuantity > r.MinStockQuantity.Value)
                        .ToList(),

                    "none" => result
                        .Where(r => !r.MinStockQuantity.HasValue)
                        .ToList(),

                    _ => result
                };
            }

            // Сортировка: проблемные вверх, потом по алфавиту
            return SortByPriority(result);
        }

        // ============================================================
        // СЧЁТЧИКИ (для плашки)
        // ============================================================
        public async Task<StockCounts> GetStockCountsAsync(
            int? warehouseSectionId = null,
            int? materialCategoryId = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            string? searchTerm = null)
        {
            var query = BuildBaseQuery(
                warehouseSectionId, materialCategoryId, materialTypeId,
                supplierId, manufacturerId, searchTerm);

            // Грузим только нужные поля — быстрее
            var minimal = await query
                .Select(v => new { v.StockQuantity, v.MinStockQuantity })
                .ToListAsync();

            var counts = new StockCounts
            {
                Total = minimal.Count
            };

            foreach (var m in minimal)
            {
                if (!m.MinStockQuantity.HasValue)
                    counts.NoMinimum++;
                else if (m.StockQuantity < m.MinStockQuantity.Value)
                    counts.Critical++;
                else if (m.StockQuantity == m.MinStockQuantity.Value)
                    counts.Warning++;
                else
                    counts.Ok++;
            }

            return counts;
        }

        // ============================================================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ============================================================

        private IQueryable<Models.Entities.MaterialVariant> BuildBaseQuery(
            int? warehouseSectionId,
            int? materialCategoryId,
            int? materialTypeId,
            int? supplierId,
            int? manufacturerId,
            string? searchTerm)
        {
            var query = _context.MaterialVariants
                .Include(v => v.MaterialType)
                    .ThenInclude(t => t.Category)
                .Include(v => v.MaterialType)
                    .ThenInclude(t => t.Unit)
                .Include(v => v.Supplier)
                .Include(v => v.Manufacturer)
                .Include(v => v.WarehouseSection)
                .AsQueryable();

            if (warehouseSectionId.HasValue && warehouseSectionId.Value > 0)
                query = query.Where(v => v.WarehouseSectionId == warehouseSectionId.Value);

            if (materialCategoryId.HasValue && materialCategoryId.Value > 0)
                query = query.Where(v => v.MaterialType != null
                                         && v.MaterialType.MaterialCategoryId == materialCategoryId.Value);

            if (materialTypeId.HasValue && materialTypeId.Value > 0)
                query = query.Where(v => v.MaterialTypeId == materialTypeId.Value);

            if (supplierId.HasValue && supplierId.Value > 0)
                query = query.Where(v => v.SupplierId == supplierId.Value);

            if (manufacturerId.HasValue && manufacturerId.Value > 0)
                query = query.Where(v => v.ManufacturerId == manufacturerId.Value);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var s = searchTerm.Trim();
                query = query.Where(v =>
                    EF.Functions.ILike(v.Name, $"%{s}%") ||
                    (v.Article != null && EF.Functions.ILike(v.Article, $"%{s}%")) ||
                    (v.Specification != null && EF.Functions.ILike(v.Specification, $"%{s}%")) ||
                    (v.MaterialType != null && EF.Functions.ILike(v.MaterialType.Name, $"%{s}%")) ||
                    (v.MaterialType != null && v.MaterialType.Category != null
                        && EF.Functions.ILike(v.MaterialType.Category.Name, $"%{s}%")) ||
                    (v.Supplier != null && EF.Functions.ILike(v.Supplier.Name, $"%{s}%")) ||
                    (v.Manufacturer != null && EF.Functions.ILike(v.Manufacturer.Name, $"%{s}%")));
            }

            return query;
        }

        /// <summary>
        /// Сортировка: сначала критические (по возрастанию остатка),
        /// потом на грани, потом нормальные — по алфавиту.
        /// </summary>
        private static List<StockReportViewModel> SortByPriority(List<StockReportViewModel> items)
        {
            return items
                .OrderBy(r =>
                {
                    if (!r.MinStockQuantity.HasValue) return 2;                  // Норма (без мин.)
                    if (r.StockQuantity < r.MinStockQuantity.Value) return 0;    // Критический
                    if (r.StockQuantity == r.MinStockQuantity.Value) return 1;   // На грани
                    return 2;                                                    // Норма
                })
                .ThenBy(r =>
                {
                    // Для критических — по возрастанию разницы (самые «пробитые» сверху)
                    if (r.MinStockQuantity.HasValue
                        && r.StockQuantity < r.MinStockQuantity.Value)
                    {
                        return r.StockQuantity - r.MinStockQuantity.Value;
                    }
                    return 0;
                })
                .ThenBy(r => r.Name)
                .ToList();
        }
    }
}