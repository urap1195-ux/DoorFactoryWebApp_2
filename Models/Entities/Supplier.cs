using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Supplier
    {
        [Key]
        public int SupplierId { get; set; }

        [Required(ErrorMessage = "Наименование поставщика обязательно")]
        [StringLength(200, ErrorMessage = "Наименование не может превышать 200 символов")]
        [Display(Name = "Наименование поставщика")]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Контактное лицо")]
        public string? ContactPerson { get; set; }

        [StringLength(20)]
        [Display(Name = "Телефон")]
        public string? Phone { get; set; }

        [StringLength(100)]
        [EmailAddress(ErrorMessage = "Некорректный формат email")]
        [Display(Name = "Рабочая почта")]
        public string? Email { get; set; }

        [StringLength(255)]
        [Display(Name = "Адрес поставщика")]
        public string? Address { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечание")]
        public string? Notes { get; set; }
    }
}