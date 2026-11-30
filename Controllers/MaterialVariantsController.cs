using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "SupplierManager", "MaterialStorekeeper")]
    public class MaterialVariantsController : BaseController
    {
        private readonly IMaterialVariantService _service;
        private readonly IMaterialTypeService _typeService;
        private readonly ISupplierService _supplierService;
        private readonly IManufacturerService _manufacturerService;
        private readonly IWarehouseSectionService _sectionService;
        private readonly ICsvExportService _csvService;
        private readonly ILogger<MaterialVariantsController> _logger;

        public MaterialVariantsController(
            IMaterialVariantService service,
            IMaterialTypeService typeService,
            ISupplierService supplierService,
            IManufacturerService manufacturerService,
            IWarehouseSectionService sectionService,
            ICsvExportService csvService,
            ILogger<MaterialVariantsController> logger)
        {
            _service = service;
            _typeService = typeService;
            _supplierService = supplierService;
            _manufacturerService = manufacturerService;
            _sectionService = sectionService;
            _csvService = csvService;
            _logger = logger;
        }

        // ============================================================
        // ГЛАВНАЯ СТРАНИЦА С ПАГИНАЦИЕЙ И ФИЛЬТРАМИ
        // ============================================================
        public async Task<IActionResult> Index(
            string? searchTerm = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            int? warehouseSectionId = null,
            int page = 1,
            int pageSize = 20)
        {
            var (items, totalCount) = await _service.GetPagedAsync(
                searchTerm, materialTypeId, supplierId, manufacturerId, warehouseSectionId,
                page, pageSize);

            // Справочники для фильтров
            ViewBag.MaterialTypes = await _typeService.GetAllAsync();
            ViewBag.Suppliers = await _supplierService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync();

            // Сохранение фильтров
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedMaterialTypeId = materialTypeId;
            ViewBag.SelectedSupplierId = supplierId;
            ViewBag.SelectedManufacturerId = manufacturerId;
            ViewBag.SelectedWarehouseSectionId = warehouseSectionId;

            // Пагинация
            var pagination = new PaginationViewModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Action = nameof(Index),
                Controller = "MaterialVariants",
                QueryParams = new Dictionary<string, string?>
                {
                    ["searchTerm"] = searchTerm,
                    ["materialTypeId"] = materialTypeId?.ToString(),
                    ["supplierId"] = supplierId?.ToString(),
                    ["manufacturerId"] = manufacturerId?.ToString(),
                    ["warehouseSectionId"] = warehouseSectionId?.ToString(),
                    ["pageSize"] = pageSize.ToString()
                }
            };

            ViewBag.Pagination = pagination;

            return View(items);
        }

        // ============================================================
        // ЭКСПОРТ В CSV
        // ============================================================
        public async Task<IActionResult> ExportCsv(
            string? searchTerm = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            int? warehouseSectionId = null)
        {
            var (items, _) = await _service.GetPagedAsync(
                searchTerm, materialTypeId, supplierId, manufacturerId, warehouseSectionId,
                page: 1, pageSize: int.MaxValue);

            var itemsList = items.ToList();

            // Формируем описание фильтров
            var filterParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
                filterParts.Add($"поиск: «{searchTerm}»");
            if (materialTypeId.HasValue && materialTypeId.Value > 0)
            {
                var t = await _typeService.GetByIdAsync(materialTypeId.Value);
                if (t != null) filterParts.Add($"тип: «{t.Name}»");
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
            if (warehouseSectionId.HasValue && warehouseSectionId.Value > 0)
            {
                var sec = await _sectionService.GetByIdAsync(warehouseSectionId.Value);
                if (sec != null) filterParts.Add($"секция склада: «{sec.Name}»");
            }

            var filterDescription = filterParts.Any()
                ? " по фильтру: " + string.Join(", ", filterParts)
                : string.Empty;

            var title = $"Список сырья на балансе{filterDescription} на {DateTime.Now:dd.MM.yyyy}";

            var headers = new[]
            {
                "Название", "Артикул", "Характеристики", "Тип", "Категория",
                "Поставщик", "Изготовитель", "Секция склада",
                "Цена за единицу", "Остаток", "Общая стоимость",
                "Мин. остаток", "Место хранения"
            };

            var rows = itemsList.Select(v => new string?[]
            {
                v.Name,
                v.Article ?? "—",
                v.Specification ?? "—",
                v.MaterialType?.Name ?? "—",
                v.MaterialType?.Category?.Name ?? "—",
                v.Supplier?.Name ?? "—",
                v.Manufacturer?.Name ?? "—",
                v.WarehouseSection?.Name ?? "—",
                v.Price.ToString("N2"),
                v.StockQuantity.ToString("N2"),
                v.TotalCost.ToString("N2"),
                v.MinStockQuantity?.ToString() ?? "—",
                v.StorageLocation ?? "—"
            });

            var bytes = _csvService.Generate(title, headers, rows);
            var fileName = $"material_variants_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        // ============================================================
        // CRUD (без изменений)
        // ============================================================

        public async Task<IActionResult> Create()
        {
            ViewBag.MaterialTypes = await _typeService.GetAllAsync();
            ViewBag.Suppliers = await _supplierService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaterialVariant variant)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.CreateAsync(variant);
                    TempData["Success"] = "Материал создан";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании материала");
                    ModelState.AddModelError("", "Произошла ошибка при сохранении");
                }
            }

            ViewBag.MaterialTypes = await _typeService.GetAllAsync();
            ViewBag.Suppliers = await _supplierService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync();
            return View(variant);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var variant = await _service.GetByIdAsync(id);
            if (variant == null)
                return NotFound();

            ViewBag.MaterialTypes = await _typeService.GetAllAsync();
            ViewBag.Suppliers = await _supplierService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync();
            return View(variant);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MaterialVariant variant)
        {
            if (id != variant.MaterialVariantId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(variant);
                    TempData["Success"] = "Материал обновлён";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при обновлении материала");
                    ModelState.AddModelError("", "Произошла ошибка при сохранении");
                }
            }

            ViewBag.MaterialTypes = await _typeService.GetAllAsync();
            ViewBag.Suppliers = await _supplierService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync();
            return View(variant);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var variant = await _service.GetByIdAsync(id);
            if (variant == null)
                return NotFound();
            return View(variant);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var variant = await _service.GetByIdAsync(id);
            if (variant == null)
                return NotFound();
            return View(variant);
        }
    }
}