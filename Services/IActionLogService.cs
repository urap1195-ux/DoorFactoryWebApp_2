using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Services
{
    public interface IActionLogService
    {
        // Записать действие пользователя в БД.
        Task LogAsync(UserActionLog log);

        // Получить все действия в рамках конкретной сессии.
        Task<IEnumerable<UserActionLog>> GetBySessionAsync(Guid sessionId);

        // Получить отфильтрованный список действий (для страницы отчёта).
        Task<IEnumerable<UserActionLog>> GetFilteredAsync(
            int? employeeId = null,
            DateTime? from = null,
            DateTime? to = null,
            bool? onlyErrors = null,
            string? controller = null,
            int take = 500);

        Task<IEnumerable<ActionLogSessionViewModel>> GetSessionsAsync(
            int? employeeId = null,
            DateTime? from = null,
            DateTime? to = null,
            bool? onlyWithErrors = null,
            int take = 200);
    }
}