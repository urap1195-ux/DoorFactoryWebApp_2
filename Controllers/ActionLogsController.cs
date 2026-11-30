using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin")] //Атрибут доступа согласно роли
    public class ActionLogsController : BaseController
    {
        private readonly IActionLogService _actionLogService;
        private readonly IEmployeeService _employeeService;

        public ActionLogsController(
            IActionLogService actionLogService,
            IEmployeeService employeeService)
        {
            _actionLogService = actionLogService;
            _employeeService = employeeService;
        }

        public async Task<IActionResult> Index(
            int? employeeId,
            DateTime? from,
            DateTime? to,
            bool? onlyErrors)
        {
            // Фильтр по дате "to" делаем включающим до конца дня
            var toInclusive = to?.Date.AddDays(1).AddSeconds(-1);

            var sessions = await _actionLogService.GetSessionsAsync(
                employeeId: employeeId,
                from: from,
                to: toInclusive,
                onlyWithErrors: onlyErrors);

            // Список сотрудников для фильтра (у кого есть аккаунт)
            ViewBag.Employees = await _employeeService.GetAllAsync();

            // Возвращаем в представление выбранные фильтры
            ViewBag.SelectedEmployeeId = employeeId;
            ViewBag.From = from?.ToString("yyyy-MM-dd");
            ViewBag.To = to?.ToString("yyyy-MM-dd");
            ViewBag.OnlyErrors = onlyErrors == true;

            return View(sessions);
        }

        public async Task<IActionResult> Details(Guid sessionId)
        {
            if (sessionId == Guid.Empty)
                return NotFound();

            var logs = await _actionLogService.GetBySessionAsync(sessionId);

            // Даже если записей нет — покажем страницу с пустотой
            ViewBag.SessionId = sessionId;
            return View(logs);
        }
    }
}