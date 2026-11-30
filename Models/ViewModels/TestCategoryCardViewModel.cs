using System;

namespace DoorFactoryWebApp.Models.ViewModels
{
    // Данные одной карточки раздела тестирования на странице /Testing.
    public class TestCategoryCardViewModel
    {
        public int TestCategoryId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; }

        // Количество кейсов по типам
        public int TotalManualCases { get; set; }
        public int TotalAutoCases { get; set; }
        public int TotalCases => TotalManualCases + TotalAutoCases;

        // Активный прогон
        public int? ActiveRunId { get; set; }
        public DateTime? ActiveRunStartedAt { get; set; }
        public int ActiveManualSaved { get; set; }
        public int ActiveAutoSaved { get; set; }
        public bool ActiveManualCompleted { get; set; }
        public bool ActiveAutoCompleted { get; set; }

        // Последний завершённый прогон
        public int? LastCompletedRunId { get; set; }
        public DateTime? LastCompletedAt { get; set; }
        public int LastManualPassed { get; set; }
        public int LastManualFailed { get; set; }
        public int LastManualSkipped { get; set; }
        public int LastAutoPassed { get; set; }
        public int LastAutoFailed { get; set; }
        public int LastAutoSkipped { get; set; }

        public bool HasActiveRun => ActiveRunId.HasValue;
        public bool HasHistory => LastCompletedRunId.HasValue;
    }
}