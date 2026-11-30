using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;

namespace DoorFactoryWebApp.Middleware
{
    public class ActionLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ActionLoggingMiddleware> _logger;

        // Префиксы путей, которые НЕ логируем (статика, favicon и т.п.)
        private static readonly string[] ExcludedPrefixes =
        {
            "/css", "/js", "/lib", "/images", "/favicon", "/_framework", "/_vs"
        };

        public ActionLoggingMiddleware(RequestDelegate next, ILogger<ActionLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(
            HttpContext context,
            IActionLogService actionLogService,
            ILoggerService fileLogger)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            if (ShouldSkip(path))
            {
                await _next(context);
                return;
            }

            var stopwatch = Stopwatch.StartNew();
            Exception? caughtException = null;

            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                caughtException = ex;
                throw; // пробрасываем дальше — пусть ExceptionHandlingMiddleware обработает
            }
            finally
            {
                stopwatch.Stop();

                try
                {
                    await WriteLogAsync(context, actionLogService, fileLogger,
                                        stopwatch.ElapsedMilliseconds, caughtException);
                }
                catch (Exception logEx)
                {
                    // Никогда не валим запрос из-за логирования
                    _logger.LogError(logEx, "Ошибка при записи лога действия");
                }
            }
        }

        private static bool ShouldSkip(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;

            foreach (var prefix in ExcludedPrefixes)
            {
                if (path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private async Task WriteLogAsync(
            HttpContext context,
            IActionLogService actionLogService,
            ILoggerService fileLogger,
            long durationMs,
            Exception? ex)
        {
            var session = context.Session;

            // Достаём данные из сессии
            Guid? sessionId = null;
            var sessionIdStr = session.GetString("SessionId");
            if (Guid.TryParse(sessionIdStr, out var parsedSid))
                sessionId = parsedSid;

            int? employeeId = null;
            var employeeIdStr = session.GetString("EmployeeId");
            if (int.TryParse(employeeIdStr, out var parsedEid))
                employeeId = parsedEid;

            var username = session.GetString("Username");
            var roleName = session.GetString("UserRoleName");
            var employeeName = session.GetString("EmployeeName") ?? "anonymous";

            // Определяем контроллер/действие из маршрута
            var routeData = context.GetRouteData();
            var controller = routeData?.Values["controller"]?.ToString();
            var action = routeData?.Values["action"]?.ToString();

            var statusCode = context.Response.StatusCode;
            var isError = ex != null || statusCode >= 400;

            var log = new UserActionLog
            {
                Timestamp = DateTime.UtcNow,
                SessionId = sessionId,
                EmployeeId = employeeId,
                Username = username,
                RoleName = roleName,
                Controller = controller,
                Action = action,
                HttpMethod = context.Request.Method,
                Path = context.Request.Path.Value,
                StatusCode = statusCode,
                DurationMs = durationMs,
                IpAddress = context.Connection.RemoteIpAddress?.ToString(),
                IsError = isError,
                ErrorMessage = ex != null
                    ? $"{ex.GetType().Name}: {ex.Message}"
                    : (isError ? $"HTTP {statusCode}" : null)
            };

            // 1. Пишем в БД
            await actionLogService.LogAsync(log);

            // 2. Пишем в файл
            var sessionShort = sessionId.HasValue
                ? sessionId.Value.ToString().Substring(0, 8)
                : "no-session";

            var fileMessage =
                $"[Session:{sessionShort}] [{username ?? "anon"}({employeeName})] " +
                $"{context.Request.Method} {context.Request.Path} → {statusCode} ({durationMs} ms)";

            if (ex != null)
            {
                fileLogger.LogError(fileMessage, ex, LogCategory.Errors);
            }
            else if (statusCode >= 500)
            {
                fileLogger.LogError(fileMessage, null, LogCategory.Errors);
            }
            else if (statusCode >= 400)
            {
                fileLogger.LogWarning(fileMessage, LogCategory.Errors);
            }
            else
            {
                fileLogger.LogInfo(fileMessage, LogCategory.Actions);
            }
        }
    }
}