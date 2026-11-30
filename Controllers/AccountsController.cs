using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Attributes;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin")] //Атрибут доступа согласно роли
    public class AccountsController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly IEmployeeService _employeeService;
        private readonly IRoleService _roleService;
        private readonly ILogger<AccountsController> _logger;

        public AccountsController(
            IAccountService accountService,
            IEmployeeService employeeService,
            IRoleService roleService,
            ILogger<AccountsController> logger)
        {
            _accountService = accountService;
            _employeeService = employeeService;
            _roleService = roleService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var accounts = await _accountService.GetAllAsync();
            return View(accounts);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Employees = await _employeeService.GetAllAsync();
            ViewBag.Roles = await _roleService.GetAllAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AccountEditViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _accountService.CreateAsync(model);
                    TempData["Success"] = "Учётная запись создана";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.Employees = await _employeeService.GetAllAsync();
            ViewBag.Roles = await _roleService.GetAllAsync();
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var account = await _accountService.GetByIdAsync(id);
            if (account == null)
                return NotFound();

            var model = new AccountEditViewModel
            {
                AccountId = account.AccountId,
                EmployeeId = account.EmployeeId,
                EmployeeFullName = account.Employee?.FullName ?? "Неизвестно",
                Username = account.Username,
                RoleId = account.RoleId
            };

            ViewBag.Employees = await _employeeService.GetAllAsync();
            ViewBag.Roles = await _roleService.GetAllAsync();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, AccountEditViewModel model)
        {
            if (id != model.AccountId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _accountService.UpdateAsync(model);
                    TempData["Success"] = "Учётная запись обновлена";
                    return RedirectToAction(nameof(Index));
                }
                catch (KeyNotFoundException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

            ViewBag.Employees = await _employeeService.GetAllAsync();
            ViewBag.Roles = await _roleService.GetAllAsync();
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var account = await _accountService.GetByIdAsync(id);
            if (account == null)
                return NotFound();
            return View(account);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _accountService.DeleteAsync(id);
                TempData["Success"] = "Учётная запись удалена";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}