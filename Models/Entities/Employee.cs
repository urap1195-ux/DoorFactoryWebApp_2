using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Employee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Position { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [StringLength(100)]
        [EmailAddress]
        public string? Email { get; set; }

        public DateTime HireDate { get; set; }

        public bool IsActive { get; set; }

        // Навигационное свойство (один-к-одному)
        public virtual EmployeePersonalInfo? PersonalInfo { get; set; }

        [InverseProperty(nameof(Account.Employee))]
        public virtual Account? Account { get; set; }
        public virtual ICollection<Order>? Orders { get; set; }
    }
}