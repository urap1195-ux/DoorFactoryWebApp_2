using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Выберите клиента")]
        [Display(Name = "Клиент")]
        public int ClientId { get; set; }
        [ForeignKey(nameof(ClientId))]
        public virtual Client? Client { get; set; } = null!;

        [Required(ErrorMessage = "Выберите менеджера")]
        [Display(Name = "Менеджер")]
        public int ManagerId { get; set; }
        [ForeignKey(nameof(ManagerId))]
        public virtual Employee? Manager { get; set; } = null!;

        [Required]
        [Display(Name = "Дата заказа")]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Дата сдачи заказа")]
        public DateTime? CompletionDate { get; set; }

        [Required]
        [Display(Name = "Статус заказа")]
        public OrderStatus Status { get; set; } = OrderStatus.InProcessing;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Сумма заказа")]
        public decimal TotalAmount { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечание")]
        public string? Notes { get; set; }

        // Коллекция материалов, использованных в заказе
        public virtual ICollection<OrderMaterial>? OrderMaterials { get; set; }
    }
}