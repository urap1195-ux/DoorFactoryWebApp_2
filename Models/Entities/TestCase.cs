using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class TestCase
    {
        [Key]
        public int TestCaseId { get; set; }

        [Required]
        public int TestCategoryId { get; set; }
        [ForeignKey(nameof(TestCategoryId))]
        public virtual TestCategory? Category { get; set; }

        //Код кейса, например AUTH-001. Уникален.
        [Required]
        [StringLength(20)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(300)]
        [Display(Name = "Название")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Описание / шаги")]
        public string? Description { get; set; }

        [Display(Name = "Ожидаемый результат")]
        [StringLength(500)]
        public string? ExpectedResult { get; set; }

        [Display(Name = "Тип теста")]
        public TestType TestType { get; set; } = TestType.Manual;

        // Ключ метода для автоматических тестов.
        // null/пусто для ручных. Пример: "Auth_WrongPassword".

        [StringLength(100)]
        public string? ExecutorKey { get; set; }

        [Display(Name = "Порядок")]
        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public virtual ICollection<TestResult>? Results { get; set; }
    }
}