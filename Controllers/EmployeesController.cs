using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin", "EmployeeManager")] //Атрибут доступа согласно роли
    public class EmployeesController : BaseController
    {
        private readonly IEmployeeService _employeeService;
        private readonly IRoleService _roleService;
        private readonly IValidator<EmployeeCreateEditViewModel> _validator;
        private readonly ILogger<EmployeesController> _logger;

        public EmployeesController(IEmployeeService employeeService,
                                   IRoleService roleService,
                                   IValidator<EmployeeCreateEditViewModel> validator,
                                   ILogger<EmployeesController> logger)
        {
            _employeeService = employeeService;
            _roleService = roleService;
            _validator = validator;
            _logger = logger;
        }

        public async Task<IActionResult> Index(
            string searchTerm,
            string position,
            bool? isActive,
            DateTime? hireDateFrom,
            DateTime? hireDateTo,
            int? roleId)
        {
            try
            {
                // 1. Получаем всех сотрудников (с навигационными свойствами, если сервис их подгружает)
                var employees = await _employeeService.GetAllAsync();

                // 2. Загружаем справочники для фильтров (до применения фильтров, чтобы показать все варианты)
                var positions = employees
                    .Select(e => e.Position)
                    .Where(p => !string.IsNullOrEmpty(p))
                    .Distinct()
                    .OrderBy(p => p)
                    .ToList();

                var roles = await _roleService.GetAllAsync() ?? new List<Role>();

                // Сохраняем в ViewBag
                ViewBag.Positions = positions;
                ViewBag.Roles = roles;
                ViewBag.SearchTerm = searchTerm;
                ViewBag.SelectedPosition = position;
                ViewBag.SelectedIsActive = isActive;
                ViewBag.HireDateFrom = hireDateFrom?.ToString("yyyy-MM-dd");
                ViewBag.HireDateTo = hireDateTo?.ToString("yyyy-MM-dd");
                ViewBag.SelectedRole = roleId;

                // 3. Применяем фильтры (в памяти, т.к. employees - уже список)
                var filtered = employees.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    searchTerm = searchTerm.Trim();
                    filtered = filtered.Where(e =>
                        e.FullName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        e.Phone.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                        e.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                }

                if (!string.IsNullOrWhiteSpace(position))
                {
                    filtered = filtered.Where(e => e.Position == position);
                }

                if (isActive.HasValue)
                {
                    filtered = filtered.Where(e => e.IsActive == isActive.Value);
                }

                if (hireDateFrom.HasValue)
                {
                    filtered = filtered.Where(e => e.HireDate >= hireDateFrom.Value);
                }

                if (hireDateTo.HasValue)
                {
                    var to = hireDateTo.Value.Date.AddDays(1); // включаем весь день
                    filtered = filtered.Where(e => e.HireDate < to);
                }

                // Фильтр по роли (только если пользователь администратор и роль выбрана)
                if (roleId.HasValue && User.IsInRole("Admin"))
                {
                    filtered = filtered.Where(e => e.Account != null && e.Account.RoleId == roleId.Value);
                }

                // 4. Устанавливаем флаг администратора для представления
                ViewBag.IsAdmin = User.IsInRole("Admin");

                // 5. Возвращаем отфильтрованный список
                return View(filtered.ToList());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при загрузке списка сотрудников с фильтрацией");
                return Content($"Ошибка: {ex.Message}\n{ex.StackTrace}");
            }
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Roles = await _roleService.GetAllAsync() ?? new List<Role>();
            return View(new EmployeeCreateEditViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeCreateEditViewModel model)
        {
            var validationResult = await _validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                ViewBag.Roles = await _roleService.GetAllAsync() ?? new List<Role>();
                return View(model);
            }

            try
            {
                await _employeeService.CreateAsync(model);
                TempData["Success"] = "Сотрудник успешно создан";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании сотрудника");
                if (ex.InnerException != null)
                    _logger.LogError(ex.InnerException, "Inner exception");
                ModelState.AddModelError("", "Произошла ошибка при сохранении");
                ViewBag.Roles = await _roleService.GetAllAsync() ?? new List<Role>();
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null)
                return NotFound();

            var model = new EmployeeCreateEditViewModel
            {
                EmployeeId = employee.EmployeeId,
                FullName = employee.FullName,
                Position = employee.Position,
                Phone = employee.Phone,
                Email = employee.Email,
                HireDate = employee.HireDate,
                IsActive = employee.IsActive
            };

            if (employee.PersonalInfo != null)
            {
                model.PassportSeries = employee.PersonalInfo.PassportSeries;
                model.PassportNumber = employee.PersonalInfo.PassportNumber;
                model.PassportIssuedBy = employee.PersonalInfo.PassportIssuedBy;
                model.PassportIssueDate = employee.PersonalInfo.PassportIssueDate;
                model.PassportDepartmentCode = employee.PersonalInfo.PassportDepartmentCode;
                model.INN = employee.PersonalInfo.INN;
                model.SNILS = employee.PersonalInfo.SNILS;
                model.BirthDate = employee.PersonalInfo.BirthDate;
                model.BirthPlace = employee.PersonalInfo.BirthPlace;
                model.RegistrationAddress = employee.PersonalInfo.RegistrationAddress;
                model.Citizenship = employee.PersonalInfo.Citizenship;
            }

            if (employee.Account != null)
            {
                model.RoleId = employee.Account.RoleId;
            }

            ViewBag.Roles = await _roleService.GetAllAsync() ?? new List<Role>();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeCreateEditViewModel model)
        {
            if (id != model.EmployeeId)
                return NotFound();

            var validationResult = await _validator.ValidateAsync(model);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                ViewBag.Roles = await _roleService.GetAllAsync() ?? new List<Role>();
                return View(model);
            }

            try
            {
                await _employeeService.UpdateAsync(model);
                TempData["Success"] = "Сотрудник обновлён";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении сотрудника");
                if (ex.InnerException != null)
                    _logger.LogError(ex.InnerException, "Inner exception");
                ModelState.AddModelError("", "Произошла ошибка при сохранении");
                ViewBag.Roles = await _roleService.GetAllAsync() ?? new List<Role>();
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null)
                return NotFound();
            return View(employee);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await _employeeService.DeleteAsync(id);
                TempData["Success"] = "Сотрудник удалён";
                return RedirectToAction(nameof(Index));
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении сотрудника");
                TempData["Error"] = "Не удалось удалить сотрудника";
                return RedirectToAction(nameof(Index));
            }
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _employeeService.GetByIdAsync(id);
            if (employee == null)
                return NotFound();
            return View(employee);
        }
    }
}