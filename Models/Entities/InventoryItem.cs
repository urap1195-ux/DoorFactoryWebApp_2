using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DoorFactoryWebApp.Models.Entities
{
    // Одна позиция в сессии ревизии: материал + снимок учётного остатка + что посчитали.
    public class InventoryItem
    {
        [Key]
        public int InventoryItemId { get; set; }

        [Required]
        public int InventorySessionId { get; set; }

        [ForeignKey(nameof(InventorySessionId))]
        public virtual InventorySession Session { get; set; } = null!;

        [Required]
        public int MaterialVariantId { get; set; }

        [ForeignKey(nameof(MaterialVariantId))]
        public virtual MaterialVariant MaterialVariant { get; set; } = null!;

        // Снимок StockQuantity на момент старта ревизии.
        // Не меняется до конца сессии — защита от параллельных движений.
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Учётный остаток (на старте)")]
        public decimal ExpectedQuantity { get; set; }

        // Фактически посчитанное количество.
        // null = ещё не посчитано.
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Фактически посчитано")]
        public decimal? ActualQuantity { get; set; }

        // Когда кладовщик ввёл фактическое количество
        public DateTime? CountedAt { get; set; }

        [StringLength(500)]
        [Display(Name = "Примечание к позиции")]
        public string? Notes { get; set; }
    }
}