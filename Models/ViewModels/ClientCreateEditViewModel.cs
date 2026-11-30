using System;
using System.ComponentModel.DataAnnotations;
using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class ClientCreateEditViewModel
    {
        public int ClientId { get; set; }

        [Required(ErrorMessage = "ФИО или наименование обязательно")]
        [StringLength(100)]
        [Display(Name = "ФИО / Наименование клиента")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Телефон обязателен")]
        [StringLength(20)]
        [Display(Name = "Телефон клиента")]
        public string Phone { get; set; } = string.Empty;

        [EmailAddress]
        [StringLength(100)]
        [Display(Name = "Электронная почта")]
        public string? Email { get; set; }

        [StringLength(200)]
        [Display(Name = "Адрес клиента")]
        public string? Address { get; set; }

        [Required]
        [Display(Name = "Тип клиента")]
        public ClientType ClientType { get; set; }

        // Поля для юридического лица
        [StringLength(12, MinimumLength = 10, ErrorMessage = "ИНН должен содержать 10 или 12 цифр")]
        [Display(Name = "ИНН Клиента")]
        public string? INN { get; set; }

        [StringLength(9, MinimumLength = 9, ErrorMessage = "КПП должен содержать 9 цифр")]
        [Display(Name = "КПП юридического лица")]
        public string? KPP { get; set; }

        [StringLength(15, MinimumLength = 13, ErrorMessage = "ОГРН должен содержать 13 или 15 цифр")]
        [Display(Name = "ОГРН юридического лица")]
        public string? OGRN { get; set; }

        [StringLength(200)]
        [Display(Name = "Адрес юридического лица")]
        public string? LegalAddress { get; set; }

        [StringLength(100)]
        [Display(Name = "Директор юридического лица")]
        public string? DirectorName { get; set; }

        // Поля для ИП
        [StringLength(15, MinimumLength = 15, ErrorMessage = "ОГРНИП должен содержать 15 цифр")]
        [Display(Name = "ОГРН индивидуального предпринимателя")]
        public string? OGRNIP { get; set; }

        [StringLength(200)]
        [Display(Name = "Адрес регистрации")]
        public string? RegistrationAddress { get; set; }
    }
}