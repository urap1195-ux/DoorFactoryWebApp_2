using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "SupplierManager", "MaterialStorekeeper")]
    public class ReportsController : BaseController
    {
        private readonly IReportService _reportService;
        private readonly IWarehouseSectionService _warehouseSectionService;
        private readonly IMaterialCategoryService _categoryService;
        private readonly IMaterialTypeService _typeService;
        private readonly ISupplierService _supplierService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ICsvExportService _csvService;

        public ReportsController(
            IReportService reportService,
            IWarehouseSectionService warehouseSectionService,
            IMaterialCategoryService categoryService,
            IMaterialTypeService typeService,
            ISupplierService supplierService,
            IManufacturerService manufacturerService,
            ICsvExportService csvService)
        {
            _reportService = reportService;
            _warehouseSectionService = warehouseSectionService;
            _categoryService = categoryService;
            _typeService = typeService;
            _supplierService = supplierService;
            _manufacturerService = manufacturerService;
            _csvService = csvService;
        }

        // ============================================================
        // ОТЧЁТ ПО ОСТАТКАМ
        // ============================================================
        public async Task<IActionResult> Stock(
            int? warehouseSectionId = null,
            int? materialCategoryId = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            string? searchTerm = null,
            string? stockStatus = null)
        {
            var data = await _reportService.GetStockReportAsync(
                warehouseSectionId, materialCategoryId, materialTypeId,
                supplierId, manufacturerId, searchTerm, stockStatus);

            // Счётчики (без учёта stockStatus)
            var counts = await _reportService.GetStockCountsAsync(
                warehouseSectionId, materialCategoryId, materialTypeId,
                supplierId, manufacturerId, searchTerm);

            await FillFilterViewBagsAsync();

            ViewBag.SelectedWarehouseSection = warehouseSectionId;
            ViewBag.SelectedCategory = materialCategoryId;
            ViewBag.SelectedMaterialType = materialTypeId;
            ViewBag.SelectedSupplier = supplierId;
            ViewBag.SelectedManufacturer = manufacturerId;
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedStockStatus = stockStatus;
            ViewBag.Counts = counts;

            return View(data);
        }

        // ============================================================
        // ЭКСПОРТ В CSV
        // ============================================================
        public async Task<IActionResult> ExportStockCsv(
            int? warehouseSectionId = null,
            int? materialCategoryId = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            string? searchTerm = null,
            string? stockStatus = null)
        {
            var data = await _reportService.GetStockReportAsync(
                warehouseSectionId, materialCategoryId, materialTypeId,
                supplierId, manufacturerId, searchTerm, stockStatus);

            var itemsList = data.ToList();

            // Формируем описание активных фильтров
            var filterParts = new List<string>();

            if (warehouseSectionId.HasValue && warehouseSectionId.Value > 0)
            {
                var ws = await _warehouseSectionService.GetByIdAsync(warehouseSectionId.Value);
                if (ws != null) filterParts.Add($"секция склада: «{ws.Name}»");
            }
            if (materialCategoryId.HasValue && materialCategoryId.Value > 0)
            {
                var c = await _categoryService.GetByIdAsync(materialCategoryId.Value);
                if (c != null) filterParts.Add($"категория: «{c.Name}»");
            }
            if (materialTypeId.HasValue && materialTypeId.Value > 0)
            {
                var t = await _typeService.GetByIdAsync(materialTypeId.Value);
                if (t != null) filterParts.Add($"тип материала: «{t.Name}»");
            }
            if (supplierId.HasValue && supplierId.Value > 0)
            {
                var s = await _supplierService.GetByIdAsync(supplierId.Value);
                if (s != null) filterParts.Add($"поставщик: «{s.Name}»");
            }
            if (manufacturerId.HasValue && manufacturerId.Value > 0)
            {
                var m = await _manufacturerService.GetByIdAsync(manufacturerId.Value);
                if (m != null) filterParts.Add($"изготовитель: «{m.Name}»");
            }
            if (!string.IsNullOrWhiteSpace(searchTerm))
                filterParts.Add($"поиск: «{searchTerm}»");

            // Фильтр по статусу
            if (!string.IsNullOrWhiteSpace(stockStatus))
            {
                var statusName = stockStatus.ToLowerInvariant() switch
                {
                    "critical" => "Только ниже минимума",
                    "warning" => "Только на грани",
                    "problem" => "Только проблемные",
                    "ok" => "Только в норме",
                    "none" => "Без минимального остатка",
                    _ => stockStatus
                };
                filterParts.Add($"статус: «{statusName}»");
            }

            var filterDescription = filterParts.Any()
                ? " по фильтру: " + string.Join(", ", filterParts)
                : string.Empty;

            var title = $"Список сырья{filterDescription} на {DateTime.Now:dd.MM.yyyy}";

            var headers = new[]
            {
                "Название", "Артикул", "Спецификация", "Тип", "Категория",
                "Секция склада", "Поставщик", "Изготовитель",
                "Мин. остаток", "Текущий остаток", "Статус", "Единица измерения",
                "Цена за единицу", "Общая стоимость"
            };

            var rows = itemsList.Select(r => new string?[]
            {
                r.Name,
                r.Article ?? "—",
                r.Specification ?? "—",
                r.MaterialTypeName ?? "—",
                r.CategoryName ?? "—",
                r.WarehouseSectionName ?? "—",
                r.SupplierName ?? "—",
                r.ManufacturerName ?? "—",
                r.MinStockQuantity?.ToString() ?? "—",
                r.StockQuantity.ToString("N2"),
                GetStatusText(r),
                r.UnitShortName ?? "—",
                r.Price.ToString("N2"),
                r.TotalCost.ToString("N2")
            });

            var bytes = _csvService.Generate(title, headers, rows);
            var fileName = $"stock_report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        // ============================================================
        // ВСПОМОГАТЕЛЬНЫЕ
        // ============================================================
        private async Task FillFilterViewBagsAsync()
        {
            ViewBag.WarehouseSections = await _warehouseSectionService.GetAllAsync();
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.MaterialTypes = await _typeService.GetAllAsync();
            ViewBag.Suppliers = await _supplierService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();
        }

        private static string GetStatusText(StockReportViewModel r)
        {
            if (!r.MinStockQuantity.HasValue) return "Без минимума";
            if (r.StockQuantity < r.MinStockQuantity.Value) return "Критический";
            if (r.StockQuantity == r.MinStockQuantity.Value) return "На грани";
            return "Норма";
        }
    }
}