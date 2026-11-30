using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    // Сессия ревизии остатков сырья на складе.
    // Один кладовщик = одна сессия. Создаётся при старте ревизии.
    public class InventorySession
    {
        [Key]
        public int InventorySessionId { get; set; }

        [Required]
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        // Ставится в момент применения корректировок (apply) или отмены
        public DateTime? CompletedAt { get; set; }

        [Required]
        public InventorySessionStatus Status { get; set; } = InventorySessionStatus.InProgress;

        // Nullable, чтобы не блокировать удаление сотрудника.
        // История ревизии сохраняется, даже если сотрудник уволен.
        public int? EmployeeId { get; set; }

        [ForeignKey(nameof(EmployeeId))]
        public virtual Employee? Employee { get; set; }

        [StringLength(1000)]
        [Display(Name = "Примечания к ревизии")]
        public string? Notes { get; set; }

        public virtual ICollection<InventoryItem> Items { get; set; } = new List<InventoryItem>();
    }
}