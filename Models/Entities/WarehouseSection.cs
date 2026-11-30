using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class WarehouseSection
    {
        [Key]
        public int WarehouseSectionId { get; set; }

        [Required(ErrorMessage = "Название секции обязательно")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        [Display(Name = "Тип склада")]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Описание склада")]
        public string? Description { get; set; }
    }
}