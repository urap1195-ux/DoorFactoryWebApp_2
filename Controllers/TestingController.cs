using System;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Attributes;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;
using DoorFactoryWebApp.Services;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin")] //Атрибут доступа согласно роли
    public class TestingController : BaseController
    {
        private readonly ITestingService _testingService;
        private readonly ILogger<TestingController> _logger;

        public TestingController(ITestingService testingService, ILogger<TestingController> logger)
        {
            _testingService = testingService;
            _logger = logger;
        }

        private int GetAdminEmployeeId()
        {
            var idStr = HttpContext.Session.GetString("EmployeeId");
            if (!int.TryParse(idStr, out var id))
                throw new InvalidOperationException("Не удалось определить текущего сотрудника");
            return id;
        }

        // ГЛАВНАЯ — карточки разделов

        public async Task<IActionResult> Index()
        {
            var adminId = GetAdminEmployeeId();
            var cards = await _testingService.GetCategoryCardsAsync(adminId);
            return View(cards);
        }

         // РУЧНАЯ ЧАСТЬ

        //Открыть ручную часть прогона по категории (создаёт/находит активный прогон).
        public async Task<IActionResult> RunManual(int categoryId)
        {
            if (categoryId <= 0)
                return NotFound();

            var adminId = GetAdminEmployeeId();

            try
            {
                var run = await _testingService.GetOrCreateActiveRunAsync(categoryId, adminId);
                return RedirectToAction(nameof(RunManualById), new { runId = run.TestRunId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        //Открыть ручную часть существующего прогона.
        public async Task<IActionResult> RunManualById(int runId)
        {
            var vm = await _testingService.GetManualRunViewModelAsync(runId);
            if (vm == null)
                return NotFound();
            return View("RunManual", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveResult(TestResultInputViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Некорректные данные";
                return RedirectToAction(nameof(RunManualById), new { runId = model.TestRunId });
            }

            try
            {
                await _testingService.SaveResultAsync(model);
                TempData["Success"] = "Результат сохранён";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка сохранения результата теста");
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction(nameof(RunManualById), new { runId = model.TestRunId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteManual(int runId)
        {
            try
            {
                await _testingService.CompleteManualAsync(runId);
                TempData["Success"] = "Ручная часть прогона завершена";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка завершения ручной части прогона");
                TempData["Error"] = "Не удалось завершить ручную часть";
            }

            return RedirectToAction(nameof(Index));
        }

        // АВТО ЧАСТЬ

        //Открыть авто часть прогона по категории (создаёт/находит активный прогон).
        public async Task<IActionResult> RunAuto(int categoryId)
        {
            if (categoryId <= 0)
                return NotFound();

            var adminId = GetAdminEmployeeId();

            try
            {
                var run = await _testingService.GetOrCreateActiveRunAsync(categoryId, adminId);
                return RedirectToAction(nameof(RunAutoById), new { runId = run.TestRunId });
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        //Открыть авто часть существующего прогона.
        public async Task<IActionResult> RunAutoById(int runId)
        {
            var vm = await _testingService.GetAutoRunViewModelAsync(runId);
            if (vm == null)
                return NotFound();
            return View("RunAuto", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RestartAuto(int runId)
        {
            try
            {
                var count = await _testingService.RestartAutomaticTestsAsync(runId);
                TempData["Success"] = $"Автотесты перезапущены: выполнено {count}";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка перезапуска автотестов");
                TempData["Error"] = "Не удалось перезапустить автотесты";
            }

            return RedirectToAction(nameof(RunAutoById), new { runId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteAuto(int runId)
        {
            try
            {
                await _testingService.CompleteAutoAsync(runId);
                TempData["Success"] = "Авто часть прогона завершена";
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка завершения авто части прогона");
                TempData["Error"] = "Не удалось завершить авто часть";
            }

            return RedirectToAction(nameof(Index));
        }

        // ИСТОРИЯ

        public async Task<IActionResult> History()
        {
            var adminId = GetAdminEmployeeId();
            var runs = await _testingService.GetHistoryAsync(adminId);

            // Справочник caseId → TestType для отображения раздельных счётчиков
            var caseTypes = await _testingService.GetAllCaseTypesAsync();
            ViewBag.CaseTypes = caseTypes;

            return View(runs);
        }

        // СВОДНЫЙ ОТЧЁТ

        public async Task<IActionResult> Report(DateTime? from, DateTime? to, int? categoryId)
        {
            if (to.HasValue)
                to = to.Value.Date.AddDays(1).AddSeconds(-1);
            if (from.HasValue)
                from = from.Value.Date;

            var report = await _testingService.GetReportAsync(from, to, categoryId);
            ViewBag.Categories = await _testingService.GetAllCategoriesAsync();
            return View(report);
        }

        public async Task<IActionResult> ExportReportCsv(DateTime? from, DateTime? to, int? categoryId)
        {
            if (to.HasValue)
                to = to.Value.Date.AddDays(1).AddSeconds(-1);
            if (from.HasValue)
                from = from.Value.Date;

            var report = await _testingService.GetReportAsync(from, to, categoryId);

            var sb = new StringBuilder();
            sb.Append('\uFEFF'); // BOM для Excel UTF-8

            sb.AppendLine("DoorFactory — Отчёт по тестированию");
            sb.AppendLine($"Сформирован;{DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine($"Период с;{from?.ToString("dd.MM.yyyy") ?? "—"}");
            sb.AppendLine($"Период по;{to?.ToString("dd.MM.yyyy") ?? "—"}");
            sb.AppendLine($"Категория;{report.FilterCategoryName ?? "Все"}");
            sb.AppendLine();

            sb.AppendLine("ОБЩАЯ СТАТИСТИКА");
            sb.AppendLine("Показатель;Значение");
            sb.AppendLine($"Всего прогонов;{report.TotalRuns}");
            sb.AppendLine($"Завершённых;{report.CompletedRuns}");
            sb.AppendLine($"В процессе;{report.InProgressRuns}");
            sb.AppendLine($"Всего результатов;{report.TotalResults}");
            sb.AppendLine($"Пройдено;{report.PassedCount}");
            sb.AppendLine($"Не пройдено;{report.FailedCount}");
            sb.AppendLine($"Пропущено;{report.SkippedCount}");
            sb.AppendLine($"Процент успеха;{report.PassRate:F1}%");
            sb.AppendLine($"Последний прогон;{report.LastRunAt?.ToLocalTime().ToString("dd.MM.yyyy HH:mm") ?? "—"}");
            sb.AppendLine();

            sb.AppendLine("ПО КАТЕГОРИЯМ");
            sb.AppendLine("Категория;Прогонов;Результатов;Пройдено;Не пройдено;Пропущено;% успеха");
            foreach (var c in report.Categories)
            {
                sb.AppendLine($"{Csv(c.Name)};{c.RunCount};{c.TotalResults};{c.Passed};{c.Failed};{c.Skipped};{c.PassRate:F1}%");
            }
            sb.AppendLine();

            sb.AppendLine("ТОП ПАДАЮЩИХ ТЕСТОВ");
            sb.AppendLine("Код;Название;Категория;Попыток;Провалов;% провалов");
            foreach (var c in report.TopFailingCases)
            {
                sb.AppendLine($"{Csv(c.Code)};{Csv(c.Title)};{Csv(c.CategoryName)};{c.TotalAttempts};{c.FailedCount};{c.FailRate:F1}%");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            var fileName = $"testing_report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            return File(bytes, "text/csv; charset=utf-8", fileName);
        }

        private static string Csv(string? value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
                return "\"" + value.Replace("\"", "\"\"") + "\"";
            return value;
        }
    }
}