using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class MaterialCategory
    {
        [Key]
        public int MaterialCategoryId { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        [Display(Name = "Категория материала")]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Описание категории")]
        public string? Description { get; set; }
    }
}