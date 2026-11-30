using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Api.Inventory
{
    // ═══════════════════════════════════════════════════════════════
    // ОТЧЁТ
    // ═══════════════════════════════════════════════════════════════

    public enum InventoryReportItemStatus
    {
        NotCounted,   // не посчитано
        Match,        // совпадает
        Surplus,      // излишек
        Shortage      // недостача
    }

    public class InventoryReportItemDto
    {
        public int ItemId { get; set; }
        public int MaterialVariantId { get; set; }
        public string MaterialName { get; set; } = string.Empty;
        public string? Article { get; set; }
        public string? UnitShortName { get; set; }

        public string? WarehouseSectionName { get; set; }
        public string? StorageLocation { get; set; }

        public decimal ExpectedQuantity { get; set; }
        public decimal? ActualQuantity { get; set; }

        // Разница: Actual - Expected. null, если не посчитано.
        public decimal? Difference { get; set; }

        // Разница в деньгах: Difference * Price
        public decimal? DifferenceAmount { get; set; }

        public decimal Price { get; set; }
        public int? MinStockQuantity { get; set; }

        // Флаг: после подсчёта остаток ниже минимального
        public bool IsCritical { get; set; }

        public InventoryReportItemStatus Status { get; set; }
        public string? Notes { get; set; }
    }

    public class InventoryReportDto
    {
        public int SessionId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }

        // Сводка
        public int TotalItems { get; set; }
        public int CountedItems { get; set; }
        public int NotCountedItems { get; set; }

        public int MatchCount { get; set; }
        public int SurplusCount { get; set; }
        public int ShortageCount { get; set; }
        public int CriticalCount { get; set; }

        // Деньги
        public decimal TotalSurplusAmount { get; set; }   // сумма излишков
        public decimal TotalShortageAmount { get; set; }  // сумма недостач (положительное число)
        public decimal NetDifferenceAmount { get; set; }  // излишки - недостачи

        public List<InventoryReportItemDto> Items { get; set; } = new();
    }

    // ═══════════════════════════════════════════════════════════════
    // ПРИМЕНЕНИЕ КОРРЕКТИРОВОК
    // ═══════════════════════════════════════════════════════════════

    public class ApplyCorrectionsRequestDto
    {
        // ID позиций (InventoryItemId), которые нужно применить.
        // Кладовщик снимает галочки с тех, что хочет перепроверить.
        [Required]
        [MinLength(1, ErrorMessage = "Выберите хотя бы одну позицию для применения")]
        public List<int> ItemIds { get; set; } = new();
    }

    public class ApplyCorrectionsResponseDto
    {
        public int SessionId { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CompletedAt { get; set; }

        public int AppliedCount { get; set; }        // всего применено позиций из запроса
        public int MovementsCreated { get; set; }    // сколько движений Adjustment создано (только там, где diff != 0)
        public int SkippedZeroDiff { get; set; }     // сколько позиций совпало (движение не создавалось)
    }
}