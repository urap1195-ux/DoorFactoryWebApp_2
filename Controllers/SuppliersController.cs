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
    public class SuppliersController : BaseController
    {
        private readonly ISupplierService _service;
        private readonly ICsvExportService _csvService;
        private readonly ILogger<SuppliersController> _logger;

        public SuppliersController(
            ISupplierService service,
            ICsvExportService csvService,
            ILogger<SuppliersController> logger)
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
                Controller = "Suppliers",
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

            var title = $"Список поставщиков{filterDescription} на {DateTime.Now:dd.MM.yyyy}";

            var headers = new[]
            {
                "ID", "Наименование", "Контактное лицо",
                "Телефон", "Email", "Адрес", "Примечания"
            };

            var rows = itemsList.Select(s => new string?[]
            {
                s.SupplierId.ToString(),
                s.Name,
                s.ContactPerson ?? "—",
                s.Phone ?? "—",
                s.Email ?? "—",
                s.Address ?? "—",
                s.Notes ?? "—"
            });

            var bytes = _csvService.Generate(title, headers, rows);
            var fileName = $"suppliers_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        // ============================================================
        // CRUD (без изменений)
        // ============================================================

        [AuthorizeRoleName("Admin", "SupplierManager")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "SupplierManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Supplier supplier)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(supplier);
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        [AuthorizeRoleName("Admin", "SupplierManager")]
        public async Task<IActionResult> Edit(int id)
        {
            var supplier = await _service.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();
            return View(supplier);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "SupplierManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Supplier supplier)
        {
            if (id != supplier.SupplierId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(supplier);
                return RedirectToAction(nameof(Index));
            }
            return View(supplier);
        }

        [AuthorizeRoleName("Admin", "SupplierManager")]
        public async Task<IActionResult> Delete(int id)
        {
            var supplier = await _service.GetByIdAsync(id);
            if (supplier == null)
                return NotFound();
            return View(supplier);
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