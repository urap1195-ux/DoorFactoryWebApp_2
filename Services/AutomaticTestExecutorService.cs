using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Utils;

namespace DoorFactoryWebApp.Services
{
    public class AutomaticTestExecutorService : IAutomaticTestExecutorService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AutomaticTestExecutorService> _logger;

        public AutomaticTestExecutorService(
            ApplicationDbContext context,
            ILogger<AutomaticTestExecutorService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<int> RunAutomaticTestsForRunAsync(int testRunId)
        {
            var run = await _context.TestRuns.FindAsync(testRunId);
            if (run == null)
                return 0;

            // Автотесты активной категории, которых ещё нет в этом прогоне
            var existingCaseIds = await _context.TestResults
                .Where(r => r.TestRunId == testRunId)
                .Select(r => r.TestCaseId)
                .ToListAsync();

            var autoCases = await _context.TestCases
                .Where(tc => tc.TestCategoryId == run.TestCategoryId
                             && tc.IsActive
                             && tc.TestType == TestType.Automatic
                             && tc.ExecutorKey != null
                             && !existingCaseIds.Contains(tc.TestCaseId))
                .ToListAsync();

            if (!autoCases.Any())
                return 0;

            var newResults = new List<TestResult>();
            var passed = 0;
            var failed = 0;

            foreach (var tc in autoCases)
            {
                var (status, actual) = await ExecuteAsync(tc.ExecutorKey!);

                newResults.Add(new TestResult
                {
                    TestRunId = testRunId,
                    TestCaseId = tc.TestCaseId,
                    Status = status,
                    ActualResult = actual,
                    ExecutedAt = DateTime.UtcNow
                });

                if (status == TestResultStatus.Passed) passed++;
                else if (status == TestResultStatus.Failed) failed++;
            }

            _context.TestResults.AddRange(newResults);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Автотесты для прогона {RunId}: выполнено {Count} (passed={Passed}, failed={Failed})",
                testRunId, newResults.Count, passed, failed);

            return newResults.Count;
        }

        public async Task<int> RestartAutomaticTestsForRunAsync(int testRunId)
        {
            var run = await _context.TestRuns.FindAsync(testRunId);
            if (run == null)
                return 0;

            // Находим все авто-кейсы (по всем категориям — фильтр ниже по прогону)
            var autoCaseIds = await _context.TestCases
                .Where(tc => tc.TestType == TestType.Automatic)
                .Select(tc => tc.TestCaseId)
                .ToListAsync();

            // Удаляем только авто-результаты этого прогона
            var autoResults = await _context.TestResults
                .Where(r => r.TestRunId == testRunId && autoCaseIds.Contains(r.TestCaseId))
                .ToListAsync();

            if (autoResults.Any())
                _context.TestResults.RemoveRange(autoResults);

            // Сбрасываем авто-завершение
            run.AutoCompletedAt = null;

            // Если прогон был завершён — возвращаем в InProgress
            if (run.Status == TestRunStatus.Completed)
            {
                run.Status = TestRunStatus.InProgress;
                run.CompletedAt = null;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Автотесты прогона {RunId} сброшены, запускаем заново",
                testRunId);

            // Запускаем автотесты заново
            return await RunAutomaticTestsForRunAsync(testRunId);
        }

        // Диспетчер: ключ → проверка
        private Task<(TestResultStatus, string)> ExecuteAsync(string executorKey)
        {
            return executorKey switch
            {
                "Auth_AdminExists" => Auth_AdminExistsAsync(),
                "Auth_WrongPasswordRejected" => Auth_WrongPasswordRejectedAsync(),
                "Auth_NoEmptyUsernames" => Auth_NoEmptyUsernamesAsync(),

                "Client_LegalEntityHasInfo" => Client_LegalEntityHasInfoAsync(),
                "Client_SoleProprietorHasInfo" => Client_SoleProprietorHasInfoAsync(),
                "Client_AllHavePhone" => Client_AllHavePhoneAsync(),

                "Role_AdminHasAccounts" => Role_AdminHasAccountsAsync(),
                "Role_NamesUnique" => Role_NamesUniqueAsync(),

                "Material_NonNegativeStock" => Material_NonNegativeStockAsync(),
                "Material_CategoriesUnique" => Material_CategoriesUniqueAsync(),

                "Product_ArticlesUnique" => Product_ArticlesUniqueAsync(),

                "Security_PasswordsHashed" => Security_PasswordsHashedAsync(),

                _ => Task.FromResult<(TestResultStatus, string)>(
                        (TestResultStatus.Skipped, $"Неизвестный ExecutorKey: {executorKey}"))
            };
        }

        // Реализации проверок

        private async Task<(TestResultStatus, string)> Auth_AdminExistsAsync()
        {
            var admin = await _context.Accounts.FirstOrDefaultAsync(a => a.Username == "admin");
            if (admin == null)
                return (TestResultStatus.Failed, "Аккаунт admin не найден в БД.");

            var ok = PasswordHasher.VerifyPassword("admin123", admin.PasswordHash);
            return ok
                ? (TestResultStatus.Passed, "Аккаунт admin найден, пароль admin123 верифицируется корректно.")
                : (TestResultStatus.Failed, "Аккаунт admin найден, но пароль admin123 не совпадает с хешем.");
        }

        private async Task<(TestResultStatus, string)> Auth_WrongPasswordRejectedAsync()
        {
            var admin = await _context.Accounts.FirstOrDefaultAsync(a => a.Username == "admin");
            if (admin == null)
                return (TestResultStatus.Skipped, "Аккаунт admin не найден — нечего проверять.");

            var ok = PasswordHasher.VerifyPassword("wrongpass-!@#$", admin.PasswordHash);
            return !ok
                ? (TestResultStatus.Passed, "Неверный пароль корректно отклоняется.")
                : (TestResultStatus.Failed, "КРИТИЧНО: неверный пароль прошёл верификацию!");
        }

        private async Task<(TestResultStatus, string)> Auth_NoEmptyUsernamesAsync()
        {
            var bad = await _context.Accounts.CountAsync(a => a.Username == null || a.Username == "");
            return bad == 0
                ? (TestResultStatus.Passed, "Пустых логинов нет.")
                : (TestResultStatus.Failed, $"Найдено {bad} аккаунтов с пустым Username.");
        }

        private async Task<(TestResultStatus, string)> Client_LegalEntityHasInfoAsync()
        {
            var legalClients = await _context.Clients
                .Where(c => c.ClientType == ClientType.LegalEntity)
                .Include(c => c.LegalEntityInfo)
                .ToListAsync();

            if (!legalClients.Any())
                return (TestResultStatus.Skipped, "Клиентов-юрлиц нет.");

            var bad = legalClients.Count(c => c.LegalEntityInfo == null);
            return bad == 0
                ? (TestResultStatus.Passed, $"Все {legalClients.Count} юрлиц имеют реквизиты.")
                : (TestResultStatus.Failed, $"У {bad} юрлиц нет записи LegalEntityInfo.");
        }

        private async Task<(TestResultStatus, string)> Client_SoleProprietorHasInfoAsync()
        {
            var ipClients = await _context.Clients
                .Where(c => c.ClientType == ClientType.SoleProprietor)
                .Include(c => c.SoleProprietorInfo)
                .ToListAsync();

            if (!ipClients.Any())
                return (TestResultStatus.Skipped, "Клиентов-ИП нет.");

            var bad = ipClients.Count(c => c.SoleProprietorInfo == null);
            return bad == 0
                ? (TestResultStatus.Passed, $"Все {ipClients.Count} ИП имеют реквизиты.")
                : (TestResultStatus.Failed, $"У {bad} ИП нет записи SoleProprietorInfo.");
        }

        private async Task<(TestResultStatus, string)> Client_AllHavePhoneAsync()
        {
            var total = await _context.Clients.CountAsync();
            if (total == 0)
                return (TestResultStatus.Skipped, "Клиентов нет.");

            var bad = await _context.Clients.CountAsync(c => c.Phone == null || c.Phone == "");
            return bad == 0
                ? (TestResultStatus.Passed, $"У всех {total} клиентов заполнен телефон.")
                : (TestResultStatus.Failed, $"{bad} клиентов без телефона.");
        }

        private async Task<(TestResultStatus, string)> Role_AdminHasAccountsAsync()
        {
            var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.Name == "Admin");
            if (adminRole == null)
                return (TestResultStatus.Failed, "Роль Admin не найдена.");

            var cnt = await _context.Accounts.CountAsync(a => a.RoleId == adminRole.RoleId);
            return cnt > 0
                ? (TestResultStatus.Passed, $"Роль Admin привязана к {cnt} аккаунт(ам).")
                : (TestResultStatus.Failed, "Роль Admin не привязана ни к одному аккаунту.");
        }

        private async Task<(TestResultStatus, string)> Role_NamesUniqueAsync()
        {
            var names = await _context.Roles.Select(r => r.Name).ToListAsync();
            if (!names.Any())
                return (TestResultStatus.Skipped, "Ролей нет.");

            var empty = names.Count(n => string.IsNullOrWhiteSpace(n));
            var dups = names.Where(n => !string.IsNullOrWhiteSpace(n))
                            .GroupBy(n => n)
                            .Count(g => g.Count() > 1);

            if (empty > 0 || dups > 0)
                return (TestResultStatus.Failed,
                    $"Найдено {empty} пустых имён и {dups} дубликатов.");

            return (TestResultStatus.Passed, $"Все {names.Count} названий ролей уникальны и непусты.");
        }

        private async Task<(TestResultStatus, string)> Material_NonNegativeStockAsync()
        {
            var total = await _context.MaterialVariants.CountAsync();
            if (total == 0)
                return (TestResultStatus.Skipped, "Материалов нет.");

            var bad = await _context.MaterialVariants.CountAsync(m => m.StockQuantity < 0);
            return bad == 0
                ? (TestResultStatus.Passed, $"У всех {total} материалов остаток >= 0.")
                : (TestResultStatus.Failed, $"Найдено {bad} материалов с отрицательным остатком.");
        }

        private async Task<(TestResultStatus, string)> Material_CategoriesUniqueAsync()
        {
            var names = await _context.MaterialCategories.Select(c => c.Name).ToListAsync();
            if (!names.Any())
                return (TestResultStatus.Skipped, "Категорий материалов нет.");

            var empty = names.Count(n => string.IsNullOrWhiteSpace(n));
            var dups = names.Where(n => !string.IsNullOrWhiteSpace(n))
                            .GroupBy(n => n)
                            .Count(g => g.Count() > 1);

            if (empty > 0 || dups > 0)
                return (TestResultStatus.Failed,
                    $"Найдено {empty} пустых имён и {dups} дубликатов.");

            return (TestResultStatus.Passed, $"Все {names.Count} категорий уникальны.");
        }

        private async Task<(TestResultStatus, string)> Product_ArticlesUniqueAsync()
        {
            var articles = await _context.Products.Select(p => p.Article).ToListAsync();
            if (!articles.Any())
                return (TestResultStatus.Skipped, "Продукции нет.");

            var empty = articles.Count(a => string.IsNullOrWhiteSpace(a));
            var dups = articles.Where(a => !string.IsNullOrWhiteSpace(a))
                               .GroupBy(a => a)
                               .Count(g => g.Count() > 1);

            if (empty > 0 || dups > 0)
                return (TestResultStatus.Failed,
                    $"Найдено {empty} пустых артикулов и {dups} дубликатов.");

            return (TestResultStatus.Passed, $"Все {articles.Count} артикулов уникальны.");
        }

        private async Task<(TestResultStatus, string)> Security_PasswordsHashedAsync()
        {
            var accounts = await _context.Accounts
                .Select(a => new { a.AccountId, a.Username, a.PasswordHash })
                .ToListAsync();

            if (!accounts.Any())
                return (TestResultStatus.Skipped, "Аккаунтов нет.");

            var bad = accounts.Count(a =>
                string.IsNullOrEmpty(a.PasswordHash) ||
                !(a.PasswordHash.StartsWith("$2a$") ||
                  a.PasswordHash.StartsWith("$2b$") ||
                  a.PasswordHash.StartsWith("$2y$")));

            return bad == 0
                ? (TestResultStatus.Passed, $"Все {accounts.Count} паролей хешированы BCrypt.")
                : (TestResultStatus.Failed, $"{bad} аккаунт(ов) с некорректным хешем пароля!");
        }
    }
}