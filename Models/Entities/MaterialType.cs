using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class MaterialType
    {
        [Key]
        public int MaterialTypeId { get; set; }

        [Required(ErrorMessage = "Наименование типа материала обязательно")]
        [StringLength(200, ErrorMessage = "Наименование не может превышать 200 символов")]
        [Display(Name = "Типа материала")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Описание типа")]
        public string? Description { get; set; }

        // Связь с категорией
        public int? MaterialCategoryId { get; set; }
        [ForeignKey(nameof(MaterialCategoryId))]
        public virtual MaterialCategory? Category { get; set; }

        // Связь с единицей измерения
        public int? UnitId { get; set; }
        [ForeignKey(nameof(UnitId))]
        public virtual Unit? Unit { get; set; }

        // Коллекция вариантов
        public virtual ICollection<MaterialVariant>? Variants { get; set; }
    }
}