using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class EmployeePersonalInfo
    {
        [Key]
        public int EmployeePersonalInfoId { get; set; }

        [ForeignKey(nameof(Employee))]
        public int EmployeeId { get; set; }

        [StringLength(4, MinimumLength = 4, ErrorMessage = "Серия паспорта должна содержать 4 цифры")]
        public string? PassportSeries { get; set; }

        [StringLength(6, MinimumLength = 6, ErrorMessage = "Номер паспорта должен содержать 6 цифр")]
        public string? PassportNumber { get; set; }

        [StringLength(200)]
        public string? PassportIssuedBy { get; set; }

        [DataType(DataType.Date)]
        public DateTime? PassportIssueDate { get; set; }

        [StringLength(7, MinimumLength = 6, ErrorMessage = "Код подразделения должен содержать 6 или 7 цифр")]
        public string? PassportDepartmentCode { get; set; }

        [StringLength(12, MinimumLength = 12, ErrorMessage = "ИНН должен содержать 12 цифр")]
        public string? INN { get; set; }

        [StringLength(11, MinimumLength = 11, ErrorMessage = "СНИЛС должен содержать 11 цифр")]
        public string? SNILS { get; set; }

        [DataType(DataType.Date)]
        public DateTime? BirthDate { get; set; }

        [StringLength(200)]
        public string? BirthPlace { get; set; }

        [StringLength(200)]
        public string? RegistrationAddress { get; set; }

        [StringLength(50)]
        public string? Citizenship { get; set; }

        public virtual Employee Employee { get; set; } = null!;
    }
}