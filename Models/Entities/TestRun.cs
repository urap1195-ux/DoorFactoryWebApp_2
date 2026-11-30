using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    // Прогон тестирования одного раздела одним администратором.
    // Прогон содержит ручную и автоматическую части, которые завершаются независимо.
    public class TestRun
    {
        [Key]
        public int TestRunId { get; set; }

        [Required]
        public int TestCategoryId { get; set; }
        [ForeignKey(nameof(TestCategoryId))]
        public virtual TestCategory? Category { get; set; }

        [Required]
        public int AdminEmployeeId { get; set; }
        [ForeignKey(nameof(AdminEmployeeId))]
        public virtual Employee? Admin { get; set; }

        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        // РАЗДЕЛЬНОЕ ЗАВЕРШЕНИЕ ЧАСТЕЙ

        // Когда завершена ручная часть прогона (админ нажал «Завершить ручную часть»).
        // null — часть ещё в процессе.
        public DateTime? ManualCompletedAt { get; set; }

        // Когда завершена автоматическая часть прогона (админ нажал «Завершить авто часть»).
        // null — часть ещё в процессе или ещё не запускалась.
        public DateTime? AutoCompletedAt { get; set; }

        // ОБЩИЙ СТАТУС 
        // Status = Completed, только если ОБЕ части завершены.
        // CompletedAt = момент завершения ПОСЛЕДНЕЙ из двух частей.

        public DateTime? CompletedAt { get; set; }

        public TestRunStatus Status { get; set; } = TestRunStatus.InProgress;

        [StringLength(1000)]
        public string? Notes { get; set; }

        public virtual ICollection<TestResult>? Results { get; set; }
    }
}