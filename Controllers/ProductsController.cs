using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "ClientManager", "SupplierManager", "KommercialDirector", "SalesManager")] //Атрибут доступа согласно роли
    public class ProductsController : BaseController
    {
        private readonly IProductService _productService;
        private readonly IProductCategoryService _categoryService;
        private readonly IProductTypeService _typeService;
        private readonly IUnitService _unitService;
        private readonly IMaterialVariantService _materialVariantService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            IProductService productService,
            IProductCategoryService categoryService,
            IProductTypeService typeService,
            IUnitService unitService,
            IMaterialVariantService materialVariantService,
            ILogger<ProductsController> logger)
        {
            _productService = productService;
            _categoryService = categoryService;
            _typeService = typeService;
            _unitService = unitService;
            _materialVariantService = materialVariantService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var products = await _productService.GetAllAsync();
            return View(products);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Types = await _typeService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            ViewBag.MaterialVariants = await _materialVariantService.GetAllAsync();
            return View(new ProductCreateViewModel());
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // 1. Переносим поля из VM в сущность Product
                    var product = new Product
                    {
                        Article = model.Article,
                        Name = model.Name,
                        ProductCategoryId = model.ProductCategoryId,
                        ProductTypeId = model.ProductTypeId,
                        UnitId = model.UnitId,
                        Price = model.Price,
                        Width = model.Width,
                        Height = model.Height,
                        Depth = model.Depth,
                        ParametersJson = model.ParametersJson,
                        Description = model.Description,
                        IsActive = model.IsActive
                    };

                    // 2. Сохраняем продукт (получаем ProductId)
                    await _productService.CreateAsync(product);

                    // 3. Обработка изображения
                    if (Request.Form.Files.Count > 0)
                    {
                        var imageFile = Request.Form.Files[0];
                        var imagePath = await SaveImageAsync(imageFile, product.ProductId);
                        if (!string.IsNullOrEmpty(imagePath))
                        {
                            product.ImagePath = imagePath;
                            await _productService.UpdateAsync(product);
                        }
                    }

                    // 4. Сохраняем состав продукции
                    if (model.Materials != null && model.Materials.Any())
                    {
                        foreach (var m in model.Materials)
                        {
                            if (m.MaterialVariantId > 0 && m.Quantity > 0)
                            {
                                try
                                {
                                    await _productService.AddMaterialAsync(
                                        product.ProductId, m.MaterialVariantId, m.Quantity, m.Note);
                                }
                                catch (InvalidOperationException)
                                {
                                    // Дубликат материала — пропускаем (не должно случаться при создании)
                                }
                            }
                        }
                    }

                    TempData["Success"] = "Продукт создан";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("Article", ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при создании продукта");
                    ModelState.AddModelError("", "Произошла ошибка при сохранении");
                }
            }

            // Если ошибки — возвращаем форму со справочниками
            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Types = await _typeService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            ViewBag.MaterialVariants = await _materialVariantService.GetAllAsync();
            return View(model);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();

            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Types = await _typeService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            ViewBag.ProductMaterials = await _productService.GetProductMaterialsAsync(id);
            return View(product);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (id != product.ProductId)
                return NotFound();

            // Загружаем существующий продукт из БД, чтобы иметь доступ к старому ImagePath
            var existingProduct = await _productService.GetByIdAsync(id);
            if (existingProduct == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Обработка удаления изображения
                    if (Request.Form["deleteImage"] == "true")
                    {
                        if (!string.IsNullOrEmpty(existingProduct.ImagePath))
                        {
                            DeleteImage(existingProduct.ImagePath);
                            product.ImagePath = null;
                        }
                    }
                    else if (Request.Form.Files.Count > 0)
                    {
                        // Если загружено новое изображение
                        var imageFile = Request.Form.Files[0];
                        // Удаляем старое
                        if (!string.IsNullOrEmpty(existingProduct.ImagePath))
                            DeleteImage(existingProduct.ImagePath);

                        var imagePath = await SaveImageAsync(imageFile, product.ProductId);
                        if (!string.IsNullOrEmpty(imagePath))
                            product.ImagePath = imagePath;
                        else
                            product.ImagePath = existingProduct.ImagePath; // сохраняем старое, если новое не загружено
                    }
                    else
                    {
                        // Если изображение не меняется, сохраняем старое
                        product.ImagePath = existingProduct.ImagePath;
                    }

                    await _productService.UpdateAsync(product);
                    TempData["Success"] = "Продукт обновлён";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("ImagePath", ex.Message);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при обновлении продукта");
                    ModelState.AddModelError("", "Произошла ошибка при сохранении");
                }
            }

            ViewBag.Categories = await _categoryService.GetAllAsync();
            ViewBag.Types = await _typeService.GetAllAsync();
            ViewBag.Units = await _unitService.GetAllAsync();
            ViewBag.ProductMaterials = await _productService.GetProductMaterialsAsync(id);
            return View(product);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return View(product);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                // Удаляем изображение перед удалением продукта
                var product = await _productService.GetByIdAsync(id);
                if (product != null && !string.IsNullOrEmpty(product.ImagePath))
                    DeleteImage(product.ImagePath);

                await _productService.DeleteAsync(id);
                TempData["Success"] = "Продукт удалён";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении продукта");
                TempData["Error"] = "Не удалось удалить продукт";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return View(product);
        }

        // Управление материалами

        [AuthorizeRoleName("Admin", "KommercialDirector")]
        public async Task<IActionResult> AddMaterial(int productId)
        {
            var product = await _productService.GetByIdAsync(productId);
            if (product == null)
                return NotFound();

            ViewBag.ProductId = productId;
            ViewBag.MaterialVariants = await _materialVariantService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMaterial(int productId, int materialVariantId, decimal quantity, string? note)
        {
            if (quantity <= 0)
            {
                TempData["Error"] = "Количество должно быть больше нуля";
                return RedirectToAction("Edit", new { id = productId });
            }

            try
            {
                await _productService.AddMaterialAsync(productId, materialVariantId, quantity, note);
                TempData["Success"] = "Материал добавлен в состав продукции";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления материала");
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Edit", new { id = productId });
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveMaterial(int productId, int productMaterialId)
        {
            try
            {
                await _productService.RemoveMaterialAsync(productMaterialId);
                TempData["Success"] = "Материал удалён из состава";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления материала");
                TempData["Error"] = ex.Message;
            }
            return RedirectToAction("Edit", new { id = productId });
        }

        // Вспомогательные методы для работы с изображениями

        private async Task<string?> SaveImageAsync(IFormFile? imageFile, int productId)
        {
            if (imageFile == null || imageFile.Length == 0)
                return null;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var extension = System.IO.Path.GetExtension(imageFile.FileName).ToLower();
            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException("Недопустимый формат изображения. Разрешены: jpg, jpeg, png, gif, webp.");

            if (imageFile.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException("Размер файла не должен превышать 5 МБ.");

            var fileName = $"{productId}_{DateTime.Now.Ticks}{extension}";
            var uploadsFolder = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var filePath = System.IO.Path.Combine(uploadsFolder, fileName);
            using (var stream = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            return $"/images/products/{fileName}";
        }

        private void DeleteImage(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return;

            var fullPath = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imagePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }
    }
}