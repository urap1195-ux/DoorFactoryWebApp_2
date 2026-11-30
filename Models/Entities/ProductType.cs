using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class ProductType
    {
        [Key]
        public int ProductTypeId { get; set; }

        [Required(ErrorMessage = "Название типа обязательно")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        [Display(Name = "Название типа")]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Выберите категорию")]
        [Display(Name = "Категория")]
        public int ProductCategoryId { get; set; }
        [ForeignKey(nameof(ProductCategoryId))]
        public virtual ProductCategory? Category { get; set; } = null!;
    }
}