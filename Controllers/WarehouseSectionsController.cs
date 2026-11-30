using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "SupplierManager")] //Атрибут доступа согласно роли
    public class WarehouseSectionsController : BaseController
    {
        private readonly IWarehouseSectionService _service;
        private readonly ILogger<WarehouseSectionsController> _logger;

        public WarehouseSectionsController(IWarehouseSectionService service, ILogger<WarehouseSectionsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var sections = await _service.GetAllAsync();
            return View(sections);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(WarehouseSection section)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(section);
                return RedirectToAction(nameof(Index));
            }
            return View(section);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var section = await _service.GetByIdAsync(id);
            if (section == null)
                return NotFound();
            return View(section);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, WarehouseSection section)
        {
            if (id != section.WarehouseSectionId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(section);
                return RedirectToAction(nameof(Index));
            }
            return View(section);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var section = await _service.GetByIdAsync(id);
            if (section == null)
                return NotFound();
            return View(section);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}