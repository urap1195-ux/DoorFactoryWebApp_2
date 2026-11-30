using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class TestCategory
    {
        [Key]
        public int TestCategoryId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Название раздела")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [StringLength(10)]
        [Display(Name = "Иконка (эмодзи)")]
        public string? Icon { get; set; }

        [Display(Name = "Порядок отображения")]
        public int SortOrder { get; set; }

        public virtual ICollection<TestCase>? TestCases { get; set; }
    }
}