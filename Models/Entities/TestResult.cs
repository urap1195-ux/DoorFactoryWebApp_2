using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    // Результат прохождения одного тест-кейса в рамках прогона.
    public class TestResult
    {
        [Key]
        public int TestResultId { get; set; }

        [Required]
        public int TestRunId { get; set; }
        [ForeignKey(nameof(TestRunId))]
        public virtual TestRun? Run { get; set; }

        [Required]
        public int TestCaseId { get; set; }
        [ForeignKey(nameof(TestCaseId))]
        public virtual TestCase? TestCase { get; set; }

        public TestResultStatus Status { get; set; }

        [StringLength(1000)]
        [Display(Name = "Фактический результат")]
        public string? ActualResult { get; set; }

        [StringLength(1000)]
        [Display(Name = "Примечания")]
        public string? Notes { get; set; }

        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
    }
}