using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager", "SupplierManager")] //Атрибут доступа согласно роли
    public class OrdersController : BaseController
    {
        private readonly IOrderService _orderService;
        private readonly IClientService _clientService;
        private readonly IEmployeeService _employeeService;
        private readonly IMaterialVariantService _materialVariantService;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(
            IOrderService orderService,
            IClientService clientService,
            IEmployeeService employeeService,
            IMaterialVariantService materialVariantService,
            ILogger<OrdersController> logger)
        {
            _orderService = orderService;
            _clientService = clientService;
            _employeeService = employeeService;
            _materialVariantService = materialVariantService;
            _logger = logger;
        }

        
        public async Task<IActionResult> Index()
        {
            var orders = await _orderService.GetAllAsync();
            return View(orders);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Clients = await _clientService.GetAllAsync();
            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            if (ModelState.IsValid)
            {
                await _orderService.CreateAsync(order);
                TempData["Success"] = "Заказ создан";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clients = await _clientService.GetAllAsync();
            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View(order);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        public async Task<IActionResult> Edit(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound();

            ViewBag.Clients = await _clientService.GetAllAsync();
            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View(order);
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order order)
        {
            if (id != order.OrderId)
                return NotFound();

            if (ModelState.IsValid)
            {
                await _orderService.UpdateAsync(order);
                TempData["Success"] = "Заказ обновлён";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Clients = await _clientService.GetAllAsync();
            ViewBag.Employees = await _employeeService.GetAllAsync();
            return View(order);
        }

        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        public async Task<IActionResult> Delete(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound();
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _orderService.DeleteAsync(id);
            TempData["Success"] = "Заказ удалён";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound();
            return View(order);
        }

        // Управление материалами заказа
        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        public async Task<IActionResult> AddMaterial(int orderId)
        {
            var order = await _orderService.GetByIdAsync(orderId);
            if (order == null)
                return NotFound();

            ViewBag.OrderId = orderId;
            ViewBag.MaterialVariants = await _materialVariantService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddMaterial(int orderId, int materialVariantId, int quantity, string? note)
        {
            if (quantity <= 0)
            {
                TempData["Error"] = "Количество должно быть больше нуля";
                return RedirectToAction("Edit", new { id = orderId });
            }

            try
            {
                await _orderService.AddMaterialAsync(orderId, materialVariantId, quantity, note);
                TempData["Success"] = "Материал добавлен в заказ";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка добавления материала в заказ");
                TempData["Error"] = "Не удалось добавить материал";
            }

            return RedirectToAction("Edit", new { id = orderId });
        }

        [HttpPost]
        [AuthorizeRoleName("Admin", "KommercialDirector", "SalesManager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveMaterial(int orderMaterialId)
        {
            try
            {
                var orderId = await _orderService.GetOrderIdByOrderMaterialIdAsync(orderMaterialId);
                await _orderService.RemoveMaterialAsync(orderMaterialId);
                TempData["Success"] = "Материал удалён из заказа";
                return RedirectToAction("Edit", new { id = orderId });
            }
            catch (KeyNotFoundException)
            {
                TempData["Error"] = "Запись не найдена";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка удаления материала из заказа");
                TempData["Error"] = "Не удалось удалить материал";
                return RedirectToAction("Index");
            }
        }
    }
}