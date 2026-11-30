using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Attributes;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "ClientManager", "KommercialDirector", "SalesManager")] //Атрибут доступа согласно роли
    public class ProductTypesController : BaseController
    {
        private readonly IProductTypeService _service;
        private readonly IProductCategoryService _categoryService;
        private readonly ILogger<ProductTypesController> _logger;

        public ProductTypesController(IProductTypeService service, IProductCategoryService categoryService, ILogger<ProductTypesController> logger)
        {
            _service = service;
            _categoryService = categoryService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var types = await _service.GetAllAsync();
            return View(types);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductType type)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.CreateAsync(type);
                    TempData["Success"] = "Тип создан";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                }
            }
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(type);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Edit(int id)
        {
            var type = await _service.GetByIdAsync(id);
            if (type == null)
                return NotFound();

            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(type);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductType type)
        {
            if (id != type.ProductTypeId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(type);
                    TempData["Success"] = "Тип обновлён";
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
            ViewBag.Categories = await _categoryService.GetAllAsync();
            return View(type);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Delete(int id)
        {
            var type = await _service.GetByIdAsync(id);
            if (type == null)
                return NotFound();
            return View(type);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                TempData["Success"] = "Тип удалён";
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