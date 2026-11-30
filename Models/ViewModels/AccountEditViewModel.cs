using System.ComponentModel.DataAnnotations;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class AccountEditViewModel
    {
        public int AccountId { get; set; }

        [Required(ErrorMessage = "Выберите сотрудника")]
        public int EmployeeId { get; set; }

        [Display(Name = "Сотрудник")]
        public string EmployeeFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Логин обязателен")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 50 символов")]
        [Display(Name = "Логин")]
        public string Username { get; set; } = string.Empty;

        [Display(Name = "Пароль")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        [DataType(DataType.Password)]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Роль обязательна")]
        [Display(Name = "Роль")]
        public int RoleId { get; set; } // заменяет UserRole Role
    }
}