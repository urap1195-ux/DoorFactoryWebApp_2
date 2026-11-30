using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Manufacturer
    {
        [Key]
        public int ManufacturerId { get; set; }

        [Required(ErrorMessage = "Наименование изготовителя обязательно")]
        [StringLength(200, ErrorMessage = "Наименование не может превышать 200 символов")]
        [Display(Name = "Наименование изготовителя")]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Описание")]
        public string? Description { get; set; }

        [StringLength(200)]
        [Display(Name = "Страна")]
        public string? Country { get; set; }
    }
}