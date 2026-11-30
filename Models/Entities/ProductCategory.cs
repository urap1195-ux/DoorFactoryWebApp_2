using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class ProductCategory
    {
        [Key]
        public int ProductCategoryId { get; set; }

        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        [Display(Name = "Название категории")]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }
    }
}