using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "SupplierManager")] //Атрибут доступа согласно роли
    public class UnitsController : BaseController
    {
        private readonly IUnitService _service;
        private readonly ILogger<UnitsController> _logger;

        public UnitsController(IUnitService service, ILogger<UnitsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var units = await _service.GetAllAsync();
            return View(units);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Unit unit)
        {
            if (ModelState.IsValid)
            {
                await _service.CreateAsync(unit);
                return RedirectToAction(nameof(Index));
            }
            return View(unit);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var unit = await _service.GetByIdAsync(id);
            if (unit == null)
                return NotFound();
            return View(unit);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Unit unit)
        {
            if (id != unit.UnitId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _service.UpdateAsync(unit);
                return RedirectToAction(nameof(Index));
            }
            return View(unit);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var unit = await _service.GetByIdAsync(id);
            if (unit == null)
                return NotFound();
            return View(unit);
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