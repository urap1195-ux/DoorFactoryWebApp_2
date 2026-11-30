using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    public class MaterialMovement
    {
        [Key]
        public int MaterialMovementId { get; set; }

        [Required(ErrorMessage = "Выберите материал")]
        public int MaterialVariantId { get; set; }
        [ForeignKey(nameof(MaterialVariantId))]
        public virtual MaterialVariant? MaterialVariant { get; set; }

        [Required(ErrorMessage = "Выберите тип движения")]
        public MovementType MovementType { get; set; }

        [Required(ErrorMessage = "Укажите количество")]
        public decimal Quantity { get; set; }

        [Display(Name = "Цена за единицу")]
        public decimal? UnitPrice { get; set; }

        [Display(Name = "Общая стоимость")]
        public decimal? TotalCost { get; set; }

        [Display(Name = "Дата движения")]
        public DateTime? MovementDate { get; set; }

        [Display(Name = "Изготовитель")]
        public int? ManufacturerId { get; set; }
        [ForeignKey(nameof(ManufacturerId))]
        public virtual Manufacturer? Manufacturer { get; set; }

        [Display(Name = "Принял (кладовщик)")]
        public int? ReceivedByEmployeeId { get; set; }
        [ForeignKey(nameof(ReceivedByEmployeeId))]
        public virtual Employee? ReceivedBy { get; set; }

        [Display(Name = "Отпустил (кладовщик)")]
        public int? ReleasedByEmployeeId { get; set; }
        [ForeignKey(nameof(ReleasedByEmployeeId))]
        public virtual Employee? ReleasedBy { get; set; }

        [Display(Name = "Запросил")]
        public int? RequestedByEmployeeId { get; set; }
        [ForeignKey(nameof(RequestedByEmployeeId))]
        public virtual Employee? RequestedBy { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечания")]
        public string? Notes { get; set; }

        public int? OrderId { get; set; }
        [ForeignKey(nameof(OrderId))]
        public virtual Order? Order { get; set; }

        [Display(Name = "Создан новый материал")]
        public bool IsNewMaterial { get; set; }

        // Ссылка на сессию ревизии, если это движение — корректировка по итогам ревизии
        public int? InventorySessionId { get; set; }
        [ForeignKey(nameof(InventorySessionId))]
        public virtual InventorySession? InventorySession { get; set; }
    }
}