using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DoorFactoryWebApp.Services
{
    public class ActionLogService : IActionLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ActionLogService> _logger;

        public ActionLogService(ApplicationDbContext context, ILogger<ActionLogService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task LogAsync(UserActionLog log)
        {
            try
            {
                _context.UserActionLogs.Add(log);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Ошибка записи в БД не должна валить запрос пользователя
                _logger.LogError(ex, "Не удалось записать действие пользователя в БД");
            }
        }

        public async Task<IEnumerable<UserActionLog>> GetBySessionAsync(Guid sessionId)
        {
            return await _context.UserActionLogs
                .Include(l => l.Employee)
                .Where(l => l.SessionId == sessionId)
                .OrderBy(l => l.Timestamp)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserActionLog>> GetFilteredAsync(
            int? employeeId = null,
            DateTime? from = null,
            DateTime? to = null,
            bool? onlyErrors = null,
            string? controller = null,
            int take = 500)
        {
            var query = _context.UserActionLogs
                .Include(l => l.Employee)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(l => l.EmployeeId == employeeId.Value);

            if (from.HasValue)
                query = query.Where(l => l.Timestamp >= from.Value);

            if (to.HasValue)
                query = query.Where(l => l.Timestamp <= to.Value);

            if (onlyErrors == true)
                query = query.Where(l => l.IsError);

            if (!string.IsNullOrWhiteSpace(controller))
                query = query.Where(l => l.Controller == controller);

            return await query
                .OrderByDescending(l => l.Timestamp)
                .Take(take)
                .ToListAsync();
        }

        public async Task<IEnumerable<ActionLogSessionViewModel>> GetSessionsAsync(
            int? employeeId = null,
            DateTime? from = null,
            DateTime? to = null,
            bool? onlyWithErrors = null,
            int take = 200)
        {
            // Загружаем только логи с SessionId (анонимные записи в отчёт по сессиям не попадают)
            var query = _context.UserActionLogs
                .Include(l => l.Employee)
                .Where(l => l.SessionId != null)
                .AsQueryable();

            if (employeeId.HasValue)
                query = query.Where(l => l.EmployeeId == employeeId.Value);

            if (from.HasValue)
                query = query.Where(l => l.Timestamp >= from.Value);

            if (to.HasValue)
                query = query.Where(l => l.Timestamp <= to.Value);

            var logs = await query
                .OrderByDescending(l => l.Timestamp)
                .Take(5000) // страховка от чрезмерной выборки
                .ToListAsync();

            var sessions = logs
                .GroupBy(l => l.SessionId!.Value)
                .Select(g => new ActionLogSessionViewModel
                {
                    SessionId = g.Key,
                    EmployeeId = g.Select(l => l.EmployeeId).FirstOrDefault(id => id.HasValue),
                    EmployeeName = g.Select(l => l.Employee?.FullName)
                                    .FirstOrDefault(n => !string.IsNullOrEmpty(n)),
                    Username = g.Select(l => l.Username)
                                .FirstOrDefault(n => !string.IsNullOrEmpty(n)),
                    RoleName = g.Select(l => l.RoleName)
                                .FirstOrDefault(n => !string.IsNullOrEmpty(n)),
                    StartedAt = g.Min(l => l.Timestamp),
                    EndedAt = g.Max(l => l.Timestamp),
                    ActionCount = g.Count(),
                    ErrorCount = g.Count(l => l.IsError)
                })
                .Where(s => onlyWithErrors != true || s.ErrorCount > 0)
                .OrderByDescending(s => s.StartedAt)
                .Take(take)
                .ToList();

            return sessions;
        }
    }
}