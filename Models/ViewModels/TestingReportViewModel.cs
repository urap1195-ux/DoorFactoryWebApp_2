using System;
using System.Collections.Generic;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class TestingReportViewModel
    {
        // Фильтры
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public int? FilterCategoryId { get; set; }
        public string? FilterCategoryName { get; set; }

        // Общая статистика
        public int TotalRuns { get; set; }
        public int CompletedRuns { get; set; }
        public int InProgressRuns { get; set; }
        public int TotalResults { get; set; }
        public int PassedCount { get; set; }
        public int FailedCount { get; set; }
        public int SkippedCount { get; set; }

        public double PassRate => TotalResults > 0 ? (double)PassedCount / TotalResults * 100 : 0;
        public double FailRate => TotalResults > 0 ? (double)FailedCount / TotalResults * 100 : 0;

        public DateTime? LastRunAt { get; set; }

        public List<CategoryStatsRow> Categories { get; set; } = new();
        public List<CaseStatsRow> TopFailingCases { get; set; } = new();
    }

    public class CategoryStatsRow
    {
        public int CategoryId { get; set; }
        public string? Icon { get; set; }
        public string Name { get; set; } = string.Empty;
        public int RunCount { get; set; }
        public int TotalResults { get; set; }
        public int Passed { get; set; }
        public int Failed { get; set; }
        public int Skipped { get; set; }

        public double PassRate => TotalResults > 0 ? (double)Passed / TotalResults * 100 : 0;
    }

    public class CaseStatsRow
    {
        public int TestCaseId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? CategoryName { get; set; }
        public string? CategoryIcon { get; set; }
        public int TotalAttempts { get; set; }
        public int FailedCount { get; set; }
        public int PassedCount { get; set; }
        public int SkippedCount { get; set; }

        public double FailRate => TotalAttempts > 0 ? (double)FailedCount / TotalAttempts * 100 : 0;
    }
}