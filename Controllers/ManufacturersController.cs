using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Attributes;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "SupplierManager", "MaterialStorekeeper")]
    public class ManufacturersController : BaseController
    {
        private readonly IManufacturerService _service;
        private readonly ICsvExportService _csvService;
        private readonly ILogger<ManufacturersController> _logger;

        public ManufacturersController(
            IManufacturerService service,
            ICsvExportService csvService,
            ILogger<ManufacturersController> logger)
        {
            _service = service;
            _csvService = csvService;
            _logger = logger;
        }

        // ============================================================
        // ГЛАВНАЯ СТРАНИЦА С ПАГИНАЦИЕЙ И ПОИСКОМ
        // ============================================================
        public async Task<IActionResult> Index(
            string? searchTerm = null,
            int page = 1,
            int pageSize = 20)
        {
            var (items, totalCount) = await _service.GetPagedAsync(searchTerm, page, pageSize);

            ViewBag.SearchTerm = searchTerm;

            var pagination = new PaginationViewModel
            {
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount,
                Action = nameof(Index),
                Controller = "Manufacturers",
                QueryParams = new Dictionary<string, string?>
                {
                    ["searchTerm"] = searchTerm,
                    ["pageSize"] = pageSize.ToString()
                }
            };

            ViewBag.Pagination = pagination;

            return View(items);
        }

        // ============================================================
        // ЭКСПОРТ В CSV
        // ============================================================
        public async Task<IActionResult> ExportCsv(string? searchTerm = null)
        {
            var (items, _) = await _service.GetPagedAsync(
                searchTerm, page: 1, pageSize: int.MaxValue);

            var itemsList = items.ToList();

            var filterDescription = !string.IsNullOrWhiteSpace(searchTerm)
                ? $" по фильтру: поиск: «{searchTerm}»"
                : string.Empty;

            var title = $"Список изготовителей{filterDescription} на {DateTime.Now:dd.MM.yyyy}";

            var headers = new[] { "ID", "Название", "Страна", "Описание" };

            var rows = itemsList.Select(m => new string?[]
            {
                m.ManufacturerId.ToString(),
                m.Name,
                m.Country ?? "—",
                m.Description ?? "—"
            });

            var bytes = _csvService.Generate(title, headers, rows);
            var fileName = $"manufacturers_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        // ============================================================
        // CRUD (без изменений)
        // ============================================================

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Manufacturer manufacturer)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.CreateAsync(manufacturer);
                    TempData["Success"] = "Изготовитель создан";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                }
            }
            return View(manufacturer);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var manufacturer = await _service.GetByIdAsync(id);
            if (manufacturer == null)
                return NotFound();
            return View(manufacturer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Manufacturer manufacturer)
        {
            if (id != manufacturer.ManufacturerId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(manufacturer);
                    TempData["Success"] = "Изготовитель обновлён";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException)
                {
                    return NotFound();
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                }
            }
            return View(manufacturer);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var manufacturer = await _service.GetByIdAsync(id);
            if (manufacturer == null)
                return NotFound();
            return View(manufacturer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                TempData["Success"] = "Изготовитель удалён";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
        }
    }
}