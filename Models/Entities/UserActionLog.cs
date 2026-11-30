using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    // Лог одного действия пользователя в системе.
    public class UserActionLog
    {
        [Key]
        public long UserActionLogId { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Guid текущей сессии пользователя (null для анонимных запросов)
        public Guid? SessionId { get; set; }

        public int? EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee? Employee { get; set; }

        [StringLength(50)]
        public string? Username { get; set; }

        [StringLength(50)]
        public string? RoleName { get; set; }

        [StringLength(100)]
        public string? Controller { get; set; }

        [StringLength(100)]
        public string? Action { get; set; }

        [StringLength(10)]
        public string? HttpMethod { get; set; }

        [StringLength(500)]
        public string? Path { get; set; }

        public int StatusCode { get; set; }

        public long DurationMs { get; set; }

        [StringLength(50)]
        public string? IpAddress { get; set; }

        public bool IsError { get; set; }

        public string? ErrorMessage { get; set; }
    }
}