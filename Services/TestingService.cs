using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public class TestingService : ITestingService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TestingService> _logger;
        private readonly IAutomaticTestExecutorService _autoExecutor;

        public TestingService(
            ApplicationDbContext context,
            ILogger<TestingService> logger,
            IAutomaticTestExecutorService autoExecutor)
        {
            _context = context;
            _logger = logger;
            _autoExecutor = autoExecutor;
        }

        public async Task<IEnumerable<TestCategoryCardViewModel>> GetCategoryCardsAsync(int adminEmployeeId)
        {
            var categories = await _context.TestCategories
                .OrderBy(c => c.SortOrder)
                .ToListAsync();

            // Все активные кейсы (ID, категория, тип) — для подсчёта счётчиков
            var allCases = await _context.TestCases
                .Where(tc => tc.IsActive)
                .Select(tc => new { tc.TestCaseId, tc.TestCategoryId, tc.TestType })
                .ToListAsync();

            var caseTypeById = allCases.ToDictionary(c => c.TestCaseId, c => c.TestType);

            var totalManualByCategory = allCases
                .Where(c => c.TestType == TestType.Manual)
                .GroupBy(c => c.TestCategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            var totalAutoByCategory = allCases
                .Where(c => c.TestType == TestType.Automatic)
                .GroupBy(c => c.TestCategoryId)
                .ToDictionary(g => g.Key, g => g.Count());

            // Активные прогоны текущего админа
            var activeRuns = await _context.TestRuns
                .Where(r => r.AdminEmployeeId == adminEmployeeId && r.Status == TestRunStatus.InProgress)
                .Include(r => r.Results)
                .ToListAsync();

            var activeByCategory = activeRuns
                .GroupBy(r => r.TestCategoryId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(r => r.StartedAt).First());

            // Последние завершённые прогоны по каждой категории
            var completedRuns = await _context.TestRuns
                .Where(r => r.AdminEmployeeId == adminEmployeeId && r.Status == TestRunStatus.Completed)
                .Include(r => r.Results)
                .OrderByDescending(r => r.CompletedAt)
                .ToListAsync();

            var lastCompletedByCategory = completedRuns
                .GroupBy(r => r.TestCategoryId)
                .ToDictionary(g => g.Key, g => g.First());

            var cards = new List<TestCategoryCardViewModel>();
            foreach (var cat in categories)
            {
                var card = new TestCategoryCardViewModel
                {
                    TestCategoryId = cat.TestCategoryId,
                    Name = cat.Name,
                    Description = cat.Description,
                    Icon = cat.Icon,
                    TotalManualCases = totalManualByCategory.TryGetValue(cat.TestCategoryId, out var tm) ? tm : 0,
                    TotalAutoCases = totalAutoByCategory.TryGetValue(cat.TestCategoryId, out var ta) ? ta : 0
                };

                if (activeByCategory.TryGetValue(cat.TestCategoryId, out var active))
                {
                    card.ActiveRunId = active.TestRunId;
                    card.ActiveRunStartedAt = active.StartedAt;
                    card.ActiveManualCompleted = active.ManualCompletedAt.HasValue;
                    card.ActiveAutoCompleted = active.AutoCompletedAt.HasValue;

                    var resultCaseIds = active.Results?.Select(r => r.TestCaseId).ToList() ?? new List<int>();
                    card.ActiveManualSaved = resultCaseIds.Count(id =>
                        caseTypeById.TryGetValue(id, out var t) && t == TestType.Manual);
                    card.ActiveAutoSaved = resultCaseIds.Count(id =>
                        caseTypeById.TryGetValue(id, out var t) && t == TestType.Automatic);
                }

                if (lastCompletedByCategory.TryGetValue(cat.TestCategoryId, out var last))
                {
                    card.LastCompletedRunId = last.TestRunId;
                    card.LastCompletedAt = last.CompletedAt;

                    var results = last.Results ?? new List<TestResult>();
                    var manualResults = results
                        .Where(r => caseTypeById.TryGetValue(r.TestCaseId, out var t) && t == TestType.Manual)
                        .ToList();
                    var autoResults = results
                        .Where(r => caseTypeById.TryGetValue(r.TestCaseId, out var t) && t == TestType.Automatic)
                        .ToList();

                    card.LastManualPassed = manualResults.Count(r => r.Status == TestResultStatus.Passed);
                    card.LastManualFailed = manualResults.Count(r => r.Status == TestResultStatus.Failed);
                    card.LastManualSkipped = manualResults.Count(r => r.Status == TestResultStatus.Skipped);

                    card.LastAutoPassed = autoResults.Count(r => r.Status == TestResultStatus.Passed);
                    card.LastAutoFailed = autoResults.Count(r => r.Status == TestResultStatus.Failed);
                    card.LastAutoSkipped = autoResults.Count(r => r.Status == TestResultStatus.Skipped);
                }

                cards.Add(card);
            }

            return cards;
        }

        public async Task<TestRun> GetOrCreateActiveRunAsync(int categoryId, int adminEmployeeId)
        {
            var category = await _context.TestCategories.FindAsync(categoryId);
            if (category == null)
                throw new KeyNotFoundException($"Раздел с ID {categoryId} не найден");

            var active = await _context.TestRuns
                .FirstOrDefaultAsync(r => r.TestCategoryId == categoryId
                                          && r.AdminEmployeeId == adminEmployeeId
                                          && r.Status == TestRunStatus.InProgress);

            if (active == null)
            {
                active = new TestRun
                {
                    TestCategoryId = categoryId,
                    AdminEmployeeId = adminEmployeeId,
                    StartedAt = DateTime.UtcNow,
                    Status = TestRunStatus.InProgress
                };
                _context.TestRuns.Add(active);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Начат прогон тестирования: RunId={RunId}, CategoryId={CategoryId}, AdminId={AdminId}",
                    active.TestRunId, categoryId, adminEmployeeId);
            }

            // Прогнать автотесты, если их ещё нет (идемпотентно)
            await _autoExecutor.RunAutomaticTestsForRunAsync(active.TestRunId);

            return active;
        }

        public Task<TestRunViewModel?> GetManualRunViewModelAsync(int runId)
            => BuildRunViewModelAsync(runId, TestType.Manual);

        public Task<TestRunViewModel?> GetAutoRunViewModelAsync(int runId)
            => BuildRunViewModelAsync(runId, TestType.Automatic);

        private async Task<TestRunViewModel?> BuildRunViewModelAsync(int runId, TestType caseType)
        {
            var run = await _context.TestRuns
                .Include(r => r.Category)
                .Include(r => r.Results)
                    .ThenInclude(res => res.TestCase)
                .FirstOrDefaultAsync(r => r.TestRunId == runId);

            if (run == null)
                return null;

            // Все кейсы категории (нужны для перекрёстных счётчиков)
            var allCases = await _context.TestCases
                .Where(tc => tc.TestCategoryId == run.TestCategoryId && tc.IsActive)
                .ToListAsync();

            var casesOfType = allCases
                .Where(c => c.TestType == caseType)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Code)
                .ToList();

            var manualCases = allCases.Where(c => c.TestType == TestType.Manual).ToList();
            var autoCases = allCases.Where(c => c.TestType == TestType.Automatic).ToList();

            var resultsByCase = run.Results?.ToDictionary(r => r.TestCaseId) ?? new Dictionary<int, TestResult>();

            var vm = new TestRunViewModel
            {
                TestRunId = run.TestRunId,
                TestCategoryId = run.TestCategoryId,
                CategoryName = run.Category?.Name ?? string.Empty,
                CategoryIcon = run.Category?.Icon,
                Status = run.Status,
                StartedAt = run.StartedAt,
                CompletedAt = run.CompletedAt,
                ManualCompletedAt = run.ManualCompletedAt,
                AutoCompletedAt = run.AutoCompletedAt,
                IsManual = caseType == TestType.Manual,
                ManualTotal = manualCases.Count,
                AutoTotal = autoCases.Count,
                ManualExecuted = manualCases.Count(c => resultsByCase.ContainsKey(c.TestCaseId)),
                AutoExecuted = autoCases.Count(c => resultsByCase.ContainsKey(c.TestCaseId))
            };

            foreach (var tc in casesOfType)
            {
                var item = new TestCaseItemViewModel
                {
                    TestCaseId = tc.TestCaseId,
                    Code = tc.Code,
                    Title = tc.Title,
                    Description = tc.Description,
                    ExpectedResult = tc.ExpectedResult,
                    TestType = tc.TestType,
                    SortOrder = tc.SortOrder
                };

                if (resultsByCase.TryGetValue(tc.TestCaseId, out var result))
                {
                    item.Status = result.Status;
                    item.ActualResult = result.ActualResult;
                    item.Notes = result.Notes;
                    item.ExecutedAt = result.ExecutedAt;
                }

                vm.Cases.Add(item);
            }

            return vm;
        }

        public async Task SaveResultAsync(TestResultInputViewModel model)
        {
            var run = await _context.TestRuns.FindAsync(model.TestRunId);
            if (run == null)
                throw new KeyNotFoundException($"Прогон с ID {model.TestRunId} не найден");

            if (run.ManualCompletedAt.HasValue)
                throw new InvalidOperationException("Ручная часть прогона уже завершена — изменения запрещены");

            var testCase = await _context.TestCases.FindAsync(model.TestCaseId);
            if (testCase == null)
                throw new KeyNotFoundException($"Тест-кейс с ID {model.TestCaseId} не найден");

            if (testCase.TestCategoryId != run.TestCategoryId)
                throw new InvalidOperationException("Тест-кейс не принадлежит категории прогона");

            if (testCase.TestType != TestType.Manual)
                throw new InvalidOperationException("Нельзя вручную сохранить результат автоматического теста");

            // Upsert
            var existing = await _context.TestResults
                .FirstOrDefaultAsync(r => r.TestRunId == model.TestRunId && r.TestCaseId == model.TestCaseId);

            if (existing == null)
            {
                existing = new TestResult
                {
                    TestRunId = model.TestRunId,
                    TestCaseId = model.TestCaseId,
                    Status = model.Status,
                    ActualResult = model.ActualResult,
                    Notes = model.Notes,
                    ExecutedAt = DateTime.UtcNow
                };
                _context.TestResults.Add(existing);
            }
            else
            {
                existing.Status = model.Status;
                existing.ActualResult = model.ActualResult;
                existing.Notes = model.Notes;
                existing.ExecutedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();
        }

        public async Task CompleteManualAsync(int runId)
        {
            var run = await _context.TestRuns.FindAsync(runId);
            if (run == null)
                throw new KeyNotFoundException($"Прогон с ID {runId} не найден");

            if (run.ManualCompletedAt.HasValue)
                return; // уже завершено

            run.ManualCompletedAt = DateTime.UtcNow;

            // Если авто часть тоже завершена — прогон целиком завершён
            if (run.AutoCompletedAt.HasValue)
            {
                run.Status = TestRunStatus.Completed;
                run.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Завершена ручная часть прогона: RunId={RunId}", runId);
        }

        public async Task CompleteAutoAsync(int runId)
        {
            var run = await _context.TestRuns.FindAsync(runId);
            if (run == null)
                throw new KeyNotFoundException($"Прогон с ID {runId} не найден");

            if (run.AutoCompletedAt.HasValue)
                return;

            run.AutoCompletedAt = DateTime.UtcNow;

            if (run.ManualCompletedAt.HasValue)
            {
                run.Status = TestRunStatus.Completed;
                run.CompletedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Завершена авто часть прогона: RunId={RunId}", runId);
        }

        public async Task<int> RestartAutomaticTestsAsync(int runId)
        {
            var run = await _context.TestRuns.FindAsync(runId);
            if (run == null)
                throw new KeyNotFoundException($"Прогон с ID {runId} не найден");

            return await _autoExecutor.RestartAutomaticTestsForRunAsync(runId);
        }

        public async Task<IEnumerable<TestRun>> GetHistoryAsync(int adminEmployeeId, int take = 20)
        {
            return await _context.TestRuns
                .Where(r => r.AdminEmployeeId == adminEmployeeId)
                .Include(r => r.Category)
                .Include(r => r.Results)
                .OrderByDescending(r => r.StartedAt)
                .Take(take)
                .ToListAsync();
        }

        public async Task<IEnumerable<TestCategory>> GetAllCategoriesAsync()
        {
            return await _context.TestCategories
                .OrderBy(c => c.SortOrder)
                .ToListAsync();
        }

        public async Task<TestingReportViewModel> GetReportAsync(DateTime? from, DateTime? to, int? categoryId)
        {
            var query = _context.TestRuns
                .Include(r => r.Category)
                .Include(r => r.Results)
                    .ThenInclude(res => res.TestCase)
                        .ThenInclude(tc => tc.Category)
                .AsQueryable();

            if (from.HasValue)
                query = query.Where(r => r.StartedAt >= from.Value);

            if (to.HasValue)
                query = query.Where(r => r.StartedAt <= to.Value);

            if (categoryId.HasValue)
                query = query.Where(r => r.TestCategoryId == categoryId.Value);

            var runs = await query
                .OrderByDescending(r => r.StartedAt)
                .Take(5000)
                .ToListAsync();

            var vm = new TestingReportViewModel
            {
                From = from,
                To = to,
                FilterCategoryId = categoryId,
                TotalRuns = runs.Count,
                CompletedRuns = runs.Count(r => r.Status == TestRunStatus.Completed),
                InProgressRuns = runs.Count(r => r.Status == TestRunStatus.InProgress),
                LastRunAt = runs.OrderByDescending(r => r.StartedAt).FirstOrDefault()?.StartedAt
            };

            if (categoryId.HasValue)
            {
                vm.FilterCategoryName = runs.FirstOrDefault()?.Category?.Name;
            }

            var allResults = runs
                .SelectMany(r => r.Results ?? new List<TestResult>())
                .ToList();

            vm.TotalResults = allResults.Count;
            vm.PassedCount = allResults.Count(r => r.Status == TestResultStatus.Passed);
            vm.FailedCount = allResults.Count(r => r.Status == TestResultStatus.Failed);
            vm.SkippedCount = allResults.Count(r => r.Status == TestResultStatus.Skipped);

            vm.Categories = runs
                .GroupBy(r => new { r.TestCategoryId, r.Category })
                .Select(g =>
                {
                    var results = g.SelectMany(r => r.Results ?? new List<TestResult>()).ToList();
                    return new CategoryStatsRow
                    {
                        CategoryId = g.Key.TestCategoryId,
                        Name = g.Key.Category?.Name ?? "—",
                        Icon = g.Key.Category?.Icon,
                        RunCount = g.Count(),
                        TotalResults = results.Count,
                        Passed = results.Count(r => r.Status == TestResultStatus.Passed),
                        Failed = results.Count(r => r.Status == TestResultStatus.Failed),
                        Skipped = results.Count(r => r.Status == TestResultStatus.Skipped)
                    };
                })
                .OrderByDescending(c => c.RunCount)
                .ThenBy(c => c.Name)
                .ToList();

            vm.TopFailingCases = allResults
                .GroupBy(r => new { r.TestCaseId, r.TestCase })
                .Select(g =>
                {
                    var list = g.ToList();
                    return new CaseStatsRow
                    {
                        TestCaseId = g.Key.TestCaseId,
                        Code = g.Key.TestCase?.Code ?? "",
                        Title = g.Key.TestCase?.Title ?? "",
                        CategoryName = g.Key.TestCase?.Category?.Name,
                        CategoryIcon = g.Key.TestCase?.Category?.Icon,
                        TotalAttempts = list.Count,
                        FailedCount = list.Count(r => r.Status == TestResultStatus.Failed),
                        PassedCount = list.Count(r => r.Status == TestResultStatus.Passed),
                        SkippedCount = list.Count(r => r.Status == TestResultStatus.Skipped)
                    };
                })
                .Where(c => c.FailedCount > 0)
                .OrderByDescending(c => c.FailRate)
                .ThenByDescending(c => c.FailedCount)
                .Take(10)
                .ToList();

            return vm;
        }

        public async Task<Dictionary<int, TestType>> GetAllCaseTypesAsync()
        {
            return await _context.TestCases
                .Select(tc => new { tc.TestCaseId, tc.TestType })
                .ToDictionaryAsync(x => x.TestCaseId, x => x.TestType);
        }
    }
}