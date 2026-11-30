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
    public class MaterialTypesController : BaseController
    {
        private readonly IMaterialTypeService _service;
        private readonly IMaterialCategoryService _categoryService;
        private readonly IUnitService _unitService;
        private readonly ICsvExportService _csvService;
        private readonly ILogger<MaterialTypesController> _logger;

        public MaterialTypesController(
            IMaterialTypeService service,
            IMaterialCategoryService categoryService,
            IUnitService unitService,
            ICsvExportService csvService,
            ILogger<MaterialTypesController> logger)
        {
            _service = service;
            _categoryService = categoryService;
            _unitService = unitService;
            _csvService = csvService;
            _logger = logger;
        }

        // ============================================================
        // ГЛАВНАЯ СТРАНИЦА С ПАГИНАЦИЕЙ И ФИЛЬТРАМИ
        // ============================================================
        public async Task<IActionResult> Index(
            string? searchTerm = null,
            int? categoryId = null,
            int? unitId = null,
            int page = 1,
            int pageSize = 20)
        {
            var (items, totalCount) = await _service.GetPagedAsync(
                searchTerm, categoryId, unitId, page, pageSize);

            // Справочники для фильтров
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();

            // Сохранение фильтров
            ViewBag.SearchTerm = searchTerm;
            ViewBag.SelectedCategoryId = categoryId;
            ViewBag.SelectedUnitId = unitId;

            // Модель пагинации
            var pagination = new PaginationViewModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Action = nameof(Index),
                Controller = "MaterialTypes",
                QueryParams = new Dictionary<string, string?>
                {
                    ["searchTerm"] = searchTerm,
                    ["categoryId"] = categoryId?.ToString(),
                    ["unitId"] = unitId?.ToString(),
                    ["pageSize"] = pageSize.ToString()
                }
            };

            ViewBag.Pagination = pagination;

            return View(items);
        }

        // ============================================================
        // ЭКСПОРТ В CSV (с учётом фильтров)
        // ============================================================
        public async Task<IActionResult> ExportCsv(
            string? searchTerm = null,
            int? categoryId = null,
            int? unitId = null)
        {
            // Забираем все записи по фильтрам (без пагинации — экспорт всего)
            var (items, _) = await _service.GetPagedAsync(
                searchTerm, categoryId, unitId, page: 1, pageSize: int.MaxValue);

            var itemsList = items.ToList();

            // Формируем человекочитаемое описание фильтров
            var filterParts = new List<string>();
            if (!string.IsNullOrWhiteSpace(searchTerm))
                filterParts.Add($"поиск: «{searchTerm}»");
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                var cat = await _categoryService.GetByIdAsync(categoryId.Value);
                if (cat != null) filterParts.Add($"категория: «{cat.Name}»");
            }
            if (unitId.HasValue && unitId.Value > 0)
            {
                var unit = await _unitService.GetByIdAsync(unitId.Value);
                if (unit != null) filterParts.Add($"единица: «{unit.Name}»");
            }

            var filterDescription = filterParts.Any()
                ? " по фильтру: " + string.Join(", ", filterParts)
                : string.Empty;

            var title = $"Список типов материалов{filterDescription} на {DateTime.Now:dd.MM.yyyy}";

            var headers = new[] { "ID", "Название", "Категория", "Единица измерения", "Описание" };

            var rows = itemsList.Select(m => new string?[]
            {
                m.MaterialTypeId.ToString(),
                m.Name,
                m.Category?.Name ?? "—",
                m.Unit?.Name ?? "—",
                m.Description ?? "—"
            });

            var bytes = _csvService.Generate(title, headers, rows);
            var fileName = $"material_types_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        // ============================================================
        // CRUD (без изменений)
        // ============================================================

        [AuthorizeRoleName("Admin", "SupplierManager")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "SupplierManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MaterialType materialType)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(materialType);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            return View(materialType);
        }

        [AuthorizeRoleName("Admin", "SupplierManager")]
        public async Task<IActionResult> Edit(int id)
        {
            var materialType = await _service.GetByIdAsync(id);
            if (materialType == null)
                return NotFound();

            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            return View(materialType);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "SupplierManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MaterialType materialType)
        {
            if (id != materialType.MaterialTypeId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(materialType);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            return View(materialType);
        }

        [AuthorizeRoleName("Admin", "SupplierManager")]
        public async Task<IActionResult> Delete(int id)
        {
            var materialType = await _service.GetByIdAsync(id);
            if (materialType == null)
                return NotFound();
            return View(materialType);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "SupplierManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}