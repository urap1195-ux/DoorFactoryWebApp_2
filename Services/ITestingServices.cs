using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public interface ITestingService
    {
        // Карточки всех активных разделов с раздельным прогрессом ручных/авто.
        Task<IEnumerable<TestCategoryCardViewModel>> GetCategoryCardsAsync(int adminEmployeeId);

        // Возвращает активный (InProgress) прогон по категории у текущего админа,
        // либо создаёт новый. При создании запускает автотесты.
        
        Task<TestRun> GetOrCreateActiveRunAsync(int categoryId, int adminEmployeeId);

        // Модель для страницы ручного прогона (только ручные кейсы).
        Task<TestRunViewModel?> GetManualRunViewModelAsync(int runId);

        // Модель для страницы авто-прогона (только авто кейсы).
        Task<TestRunViewModel?> GetAutoRunViewModelAsync(int runId);

        // Сохранить (или обновить) результат ручного тест-кейса.
        Task SaveResultAsync(TestResultInputViewModel model);

        // Завершить ручную часть прогона.
        Task CompleteManualAsync(int runId);

        Task CompleteAutoAsync(int runId);

        // Перезапустить автотесты (сбросить их результаты и выполнить заново).
        Task<int> RestartAutomaticTestsAsync(int runId);

        // История прогонов администратора (последние N).
        Task<IEnumerable<TestRun>> GetHistoryAsync(int adminEmployeeId, int take = 20);

        Task<IEnumerable<TestCategory>> GetAllCategoriesAsync();
        Task<TestingReportViewModel> GetReportAsync(DateTime? from, DateTime? to, int? categoryId);

        Task<Dictionary<int, TestType>> GetAllCaseTypesAsync();
    }
}