using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "Название роли обязательно")]
        [StringLength(50, ErrorMessage = "Название не может превышать 50 символов")]
        [Display(Name = "Наименование роли")]
        public string Name { get; set; } = string.Empty;

        [StringLength(255)]
        [Display(Name = "Описание роли")]
        public string? Description { get; set; }
    }
}