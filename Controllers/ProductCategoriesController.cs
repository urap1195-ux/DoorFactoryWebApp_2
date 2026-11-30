using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Attributes;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "SalesManager", "KommercialDirector", "ClientManager")] //Атрибут доступа согласно роли
    public class ProductCategoriesController : BaseController
    {
        private readonly IProductCategoryService _service;
        private readonly ILogger<ProductCategoriesController> _logger;

        public ProductCategoriesController(IProductCategoryService service, ILogger<ProductCategoriesController> logger)
        {
            _service = service;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _service.GetAllAsync();
            return View(categories);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCategory category)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _service.CreateAsync(category);
                    TempData["Success"] = "Категория создана";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Name", ex.Message);
                }
            }
            return View(category);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return View(category);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProductCategory category)
        {
            if (id != category.ProductCategoryId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _service.UpdateAsync(category);
                    TempData["Success"] = "Категория обновлена";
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
            return View(category);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _service.GetByIdAsync(id);
            if (category == null)
                return NotFound();
            return View(category);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _service.DeleteAsync(id);
                TempData["Success"] = "Категория удалена";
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