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
    [AuthorizeRoleName("Admin", "KommercialDirector", "SupplierManager", "MaterialStorekeeper")]
    public class MaterialMovementsController : BaseController
    {
        private readonly IMaterialMovementService _service;
        private readonly IMaterialVariantService _variantService;
        private readonly IMaterialTypeService _typeService;
        private readonly IManufacturerService _manufacturerService;
        private readonly ISupplierService _supplierService;
        private readonly IWarehouseSectionService _sectionService;
        private readonly IEmployeeService _employeeService;
        private readonly ICsvExportService _csvService;
        private readonly ILogger<MaterialMovementsController> _logger;

        public MaterialMovementsController(
            IMaterialMovementService service,
            IMaterialVariantService variantService,
            IMaterialTypeService typeService,
            IManufacturerService manufacturerService,
            ISupplierService supplierService,
            IWarehouseSectionService sectionService,
            IEmployeeService employeeService,
            ICsvExportService csvService,
            ILogger<MaterialMovementsController> logger)
        {
            _service = service;
            _variantService = variantService;
            _typeService = typeService;
            _manufacturerService = manufacturerService;
            _supplierService = supplierService;
            _sectionService = sectionService;
            _employeeService = employeeService;
            _csvService = csvService;
            _logger = logger;
        }

        // ============================================================
        // ГЛАВНАЯ СТРАНИЦА С ПАГИНАЦИЕЙ И ФИЛЬТРАМИ
        // ============================================================
        public async Task<IActionResult> Index(
            string? searchTerm = null,
            MovementType? movementType = null,
            int? materialVariantId = null,
            int? manufacturerId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            int page = 1,
            int pageSize = 20)
        {
            var (items, totalCount) = await _service.GetPagedAsync(
                searchTerm, movementType, materialVariantId, manufacturerId,
                dateFrom, dateTo, page, pageSize);

            // Справочники для фильтров
            ViewBag.MaterialVariants = await _variantService.GetAllAsync();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync();

            // Сохранение фильтров
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedMovementType = movementType;
            ViewBag.SelectedMaterialVariantId = materialVariantId;
            ViewBag.SelectedManufacturerId = manufacturerId;
            ViewBag.DateFrom = dateFrom?.ToString("yyyy-MM-dd");
            ViewBag.DateTo = dateTo?.ToString("yyyy-MM-dd");

            // Пагинация
            var pagination = new PaginationViewModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Action = nameof(Index),
                Controller = "MaterialMovements",
                QueryParams = new Dictionary<string, string?>
                {
                    ["searchTerm"] = searchTerm,
                    ["movementType"] = movementType?.ToString(),
                    ["materialVariantId"] = materialVariantId?.ToString(),
                    ["manufacturerId"] = manufacturerId?.ToString(),
                    ["dateFrom"] = dateFrom?.ToString("yyyy-MM-dd"),
                    ["dateTo"] = dateTo?.ToString("yyyy-MM-dd"),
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
            MovementType? movementType = null,
            int? materialVariantId = null,
            int? manufacturerId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null)
        {
            var (items, _) = await _service.GetPagedAsync(
                searchTerm, movementType, materialVariantId, manufacturerId,
                dateFrom, dateTo, page: 1, pageSize: int.MaxValue);

            var itemsList = items.ToList();

            // Формируем описание фильтров
            var filterParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
                filterParts.Add($"поиск: «{searchTerm}»");
            if (movementType.HasValue)
            {
                var typeName = movementType.Value switch
                {
                    MovementType.Receipt => "Приход",
                    MovementType.WriteOff => "Расход",
                    MovementType.Adjustment => "Корректировка",
                    _ => movementType.Value.ToString()
                };
                filterParts.Add($"тип движения: «{typeName}»");
            }
            if (materialVariantId.HasValue && materialVariantId.Value > 0)
            {
                var v = await _variantService.GetByIdAsync(materialVariantId.Value);
                if (v != null) filterParts.Add($"материал: «{v.Name}»");
            }
            if (manufacturerId.HasValue && manufacturerId.Value > 0)
            {
                var m = await _manufacturerService.GetByIdAsync(manufacturerId.Value);
                if (m != null) filterParts.Add($"изготовитель: «{m.Name}»");
            }
            if (dateFrom.HasValue)
                filterParts.Add($"с {dateFrom.Value:dd.MM.yyyy}");
            if (dateTo.HasValue)
                filterParts.Add($"по {dateTo.Value:dd.MM.yyyy}");

            var filterDescription = filterParts.Any()
                ? " по фильтру: " + string.Join(", ", filterParts)
                : string.Empty;

            var title = $"Список движений материалов{filterDescription} на {DateTime.Now:dd.MM.yyyy}";

            var headers = new[]
            {
                "ID", "Материал", "Тип движения", "Количество",
                "Цена за единицу", "Общая стоимость", "Изготовитель",
                "Принял", "Отпустил", "Запросил", "Дата", "Примечание"
            };

            var rows = itemsList.Select(m =>
            {
                var typeName = m.MovementType switch
                {
                    MovementType.Receipt => "Приход",
                    MovementType.WriteOff => "Расход",
                    MovementType.Adjustment => "Корректировка",
                    _ => m.MovementType.ToString()
                };

                return new string?[]
                {
                    m.MaterialMovementId.ToString(),
                    m.MaterialVariant?.Name ?? "—",
                    typeName,
                    m.Quantity.ToString("N2"),
                    m.UnitPrice?.ToString("N2") ?? "—",
                    m.TotalCost?.ToString("N2") ?? "—",
                    m.Manufacturer?.Name ?? "—",
                    m.ReceivedBy?.FullName ?? "—",
                    m.ReleasedBy?.FullName ?? "—",
                    m.RequestedBy?.FullName ?? "—",
                    m.MovementDate?.ToLocalTime().ToString("dd.MM.yyyy HH:mm") ?? "—",
                    m.Notes ?? "—"
                };
            });

            var bytes = _csvService.Generate(title, headers, rows);
            var fileName = $"material_movements_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        // ============================================================
        // CRUD (без изменений)
        // ============================================================

        [AuthorizeRoleName("Admin", "MaterialStorekeeper")]
        public async Task<IActionResult> Create()
        {
            ViewBag.MaterialVariants = await _variantService.GetAllAsync() ?? new List<MaterialVariant>();
            ViewBag.MaterialTypes = await _typeService.GetAllAsync() ?? new List<MaterialType>();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync() ?? new List<Manufacturer>();
            ViewBag.Suppliers = await _supplierService.GetAllAsync() ?? new List<Supplier>();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync() ?? new List<WarehouseSection>();
            ViewBag.Employees = await _employeeService.GetAllAsync() ?? new List<Employee>();

            var roleName = HttpContext.Session.GetString("UserRoleName");
            ViewBag.CanCreateNewMaterial = roleName == "Admin" || roleName == "SupplierManager" || roleName == "MaterialStorekeeper";

            return View(new MaterialMovementCreateViewModel());
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "MaterialStorekeeper")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaterialMovementCreateViewModel model)
        {
            if (model.IsNewMaterial)
            {
                if (string.IsNullOrWhiteSpace(model.NewName))
                    ModelState.AddModelError(nameof(model.NewName), "Наименование материала обязательно");
                if (string.IsNullOrWhiteSpace(model.NewArticle))
                    ModelState.AddModelError(nameof(model.NewArticle), "Артикул обязателен");
                if (model.NewMaterialTypeId == null)
                    ModelState.AddModelError(nameof(model.NewMaterialTypeId), "Выберите тип материала");
                if (model.NewPrice == null || model.NewPrice <= 0)
                    ModelState.AddModelError(nameof(model.NewPrice), "Укажите корректную цену за единицу");
            }
            else
            {
                if (model.MaterialVariantId == null || model.MaterialVariantId == 0)
                    ModelState.AddModelError(nameof(model.MaterialVariantId), "Выберите материал");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var movement = await _service.CreateAsync(model);
                    TempData["Success"] = "Движение успешно создано" + (model.IsNewMaterial ? " (новый материал добавлен)" : "");
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании движения");
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.MaterialVariants = await _variantService.GetAllAsync() ?? new List<MaterialVariant>();
            ViewBag.MaterialTypes = await _typeService.GetAllAsync() ?? new List<MaterialType>();
            ViewBag.Manufacturers = await _manufacturerService.GetAllAsync() ?? new List<Manufacturer>();
            ViewBag.Suppliers = await _supplierService.GetAllAsync() ?? new List<Supplier>();
            ViewBag.WarehouseSections = await _sectionService.GetAllAsync() ?? new List<WarehouseSection>();
            ViewBag.Employees = await _employeeService.GetAllAsync() ?? new List<Employee>();

            var roleName = HttpContext.Session.GetString("UserRoleName");
            ViewBag.CanCreateNewMaterial = roleName == "Admin" || roleName == "SupplierManager" || roleName == "MaterialStorekeeper";

            return View(model);
        }

        [AuthorizeRoleName("Admin", "MaterialStorekeeper")]
        public async Task<IActionResult> Delete(int id)
        {
            var movement = await _service.GetByIdAsync(id);
            if (movement == null)
                return NotFound();
            return View(movement);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "MaterialStorekeeper")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            TempData["Warning"] = "Движение удалено, остаток не восстановлен!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var movement = await _service.GetByIdAsync(id);
            if (movement == null)
                return NotFound();
            return View(movement);
        }

        // ============================================================
        // AJAX
        // ============================================================

        [HttpGet]
        public async Task<IActionResult> CheckArticle(string article)
        {
            if (string.IsNullOrWhiteSpace(article))
                return Json(new { exists = false, data = (object)null });

            var variant = await _variantService.GetByArticleAsync(article);
            if (variant == null)
                return Json(new { exists = false, data = (object)null });

            return Json(new
            {
                exists = true,
                data = new
                {
                    variant.MaterialVariantId,
                    variant.Name,
                    variant.Article,
                    variant.MaterialTypeId,
                    variant.SupplierId,
                    variant.ManufacturerId,
                    variant.WarehouseSectionId,
                    variant.Price,
                    variant.Specification,
                    variant.MinStockQuantity,
                    variant.StorageLocation,
                    variant.Notes
                }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetMaterialByArticle(string article)
        {
            if (string.IsNullOrWhiteSpace(article))
                return Json(new { exists = false, data = (object)null });

            var variant = await _variantService.GetByArticleAsync(article);
            if (variant == null)
                return Json(new { exists = false, data = (object)null });

            return Json(new
            {
                exists = true,
                data = new
                {
                    variant.MaterialVariantId,
                    variant.Name,
                    variant.Article,
                    variant.Price,
                    variant.MaterialTypeId,
                    variant.SupplierId,
                    variant.ManufacturerId,
                    variant.WarehouseSectionId,
                    variant.Specification,
                    variant.MinStockQuantity,
                    variant.StorageLocation,
                    variant.Notes
                }
            });
        }
    }
}