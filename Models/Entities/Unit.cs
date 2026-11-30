using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Unit
    {
        [Key]
        public int UnitId { get; set; }

        [Required(ErrorMessage = "Название единицы измерения обязательно")]
        [StringLength(50, ErrorMessage = "Название не может превышать 50 символов")]
        [Display(Name = "Наименование единицы измерения")]
        public string Name { get; set; } = string.Empty; // например, "Штука", "Метр"

        [Required(ErrorMessage = "Краткое обозначение обязательно")]
        [StringLength(10, ErrorMessage = "Краткое обозначение не может превышать 10 символов")]
        [Display(Name = "Краткое обозначение")]
        public string ShortName { get; set; } = string.Empty; // например, "шт.", "м", "м²"

        [StringLength(255)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }
    }
}