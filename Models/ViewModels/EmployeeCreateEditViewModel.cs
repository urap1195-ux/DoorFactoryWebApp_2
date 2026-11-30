using System;
using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class EmployeeCreateEditViewModel
    {
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "ФИО обязательно для заполнения")]
        [StringLength(100)]
        [Display(Name = "ФИО сотрудника")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Должность обязательна для заполнения")]
        [StringLength(50)]
        [Display(Name = "Должность сотрудника")]
        public string Position { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон обязателен для заполнения")]
        [StringLength(20)]
        [Display(Name = "Телефон сотрудника")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Некорректный email")]
        [StringLength(100)]
        [Display(Name = "Электронная почта сотрудника")]
        public string? Email { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата приема на работу")]
        public DateTime HireDate { get; set; } = DateTime.Today;

        public bool IsActive { get; set; } = true;

        // Поля из EmployeePersonalInfo
        [StringLength(4, MinimumLength = 4, ErrorMessage = "Серия паспорта должна содержать 4 цифры")]
        [Display(Name = "Серия паспорта")]
        public string? PassportSeries { get; set; }

        [StringLength(6, MinimumLength = 6, ErrorMessage = "Номер паспорта должен содержать 6 цифр")]
        [Display(Name = "Номер паспорта")]
        public string? PassportNumber { get; set; }

        [StringLength(200)]
        [Display(Name = "Кем выдан паспорт")]
        public string? PassportIssuedBy { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата выдачи паспорта")]
        public DateTime? PassportIssueDate { get; set; }

        [StringLength(7, MinimumLength = 6, ErrorMessage = "Код подразделения должен содержать 6 или 7 цифр")]
        [Display(Name = "Код подразделения")]
        public string? PassportDepartmentCode { get; set; }

        [StringLength(12, MinimumLength = 12, ErrorMessage = "ИНН должен содержать 12 цифр")]
        [Display(Name = "ИНН сотрудника")]
        public string? INN { get; set; }

        [StringLength(11, MinimumLength = 11, ErrorMessage = "СНИЛС должен содержать 11 цифр")]
        [Display(Name = "Снилс сотрудника")]
        public string? SNILS { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Дата рождения")]
        public DateTime? BirthDate { get; set; }

        [StringLength(200)]
        [Display(Name = "Место рождения")]
        public string? BirthPlace { get; set; }

        [StringLength(200)]
        [Display(Name = "Адрес регистрации")]
        public string? RegistrationAddress { get; set; }

        [StringLength(50)]
        [Display(Name = "Гражданство")]
        public string? Citizenship { get; set; }

        // Роль теперь хранится как ID из таблицы Roles
        [Display(Name = "Роль в системе")]
        public int? RoleId { get; set; }
    }
}