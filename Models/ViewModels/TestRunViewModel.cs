using System;
using System.Collections.Generic;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class TestRunViewModel
    {
        public int TestRunId { get; set; }
        public int TestCategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? CategoryIcon { get; set; }
        public TestRunStatus Status { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }

        // Раздельное завершение
        public DateTime? ManualCompletedAt { get; set; }
        public DateTime? AutoCompletedAt { get; set; }

        public List<TestCaseItemViewModel> Cases { get; set; } = new();

        // Счётчики по активному набору (ручные или авто, в зависимости от страницы)
        public int PassedCount => Cases.Count(c => c.Status == TestResultStatus.Passed);
        public int FailedCount => Cases.Count(c => c.Status == TestResultStatus.Failed);
        public int SkippedCount => Cases.Count(c => c.Status == TestResultStatus.Skipped);
        public int ExecutedCount => Cases.Count(c => c.Status.HasValue);

        // Перекрёстные счётчики — заполняются сервисом, чтобы UI показал прогресс второй части
        public int ManualTotal { get; set; }
        public int ManualExecuted { get; set; }
        public int AutoTotal { get; set; }
        public int AutoExecuted { get; set; }

        public bool ManualCompleted => ManualCompletedAt.HasValue;
        public bool AutoCompleted => AutoCompletedAt.HasValue;

        // true — страница ручных тестов; false — страница автотестов
        public bool IsManual { get; set; }
    }

    public class TestCaseItemViewModel
    {
        public int TestCaseId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ExpectedResult { get; set; }
        public TestType TestType { get; set; }
        public int SortOrder { get; set; }

        // Заполняется из TestResult, если уже сохранён
        public TestResultStatus? Status { get; set; }
        public string? ActualResult { get; set; }
        public string? Notes { get; set; }
        public DateTime? ExecutedAt { get; set; }
    }
}