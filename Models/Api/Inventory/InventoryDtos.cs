using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Api.Inventory
{
    // ═══════════════════════════════════════════════════════════════
    // ОБЩИЕ DTO
    // ═══════════════════════════════════════════════════════════════

    // Одна позиция ревизии — то, что видит кладовщик в списке
    public class InventoryItemDto
    {
        public int ItemId { get; set; }
        public int MaterialVariantId { get; set; }

        public string MaterialName { get; set; } = string.Empty;
        public string? Article { get; set; }
        public string? Specification { get; set; }

        // Иерархия для удобной группировки в UI
        public string? MaterialTypeName { get; set; }
        public string? CategoryName { get; set; }
        public string? UnitShortName { get; set; }

        // Место хранения — критично для маршрута по складу
        public string? WarehouseSectionName { get; set; }
        public string? StorageLocation { get; set; }

        // Остатки
        public decimal ExpectedQuantity { get; set; }        // снимок на момент старта
        public decimal CurrentStockQuantity { get; set; }    // актуальный в системе (может измениться из-за движений)
        public int? MinStockQuantity { get; set; }

        // Результат подсчёта (null — ещё не посчитано)
        public decimal? ActualQuantity { get; set; }
        public DateTime? CountedAt { get; set; }
        public string? Notes { get; set; }
    }

    // ═══════════════════════════════════════════════════════════════
    // СТАРТ СЕССИИ
    // ═══════════════════════════════════════════════════════════════

    public class StartSessionRequestDto
    {
        // Если у кладовщика есть активная сессия:
        //   false (или не передано) — вернуть существующую
        //   true — отменить старую (Cancelled) и создать новую
        public bool StartNew { get; set; } = false;

        [StringLength(1000)]
        public string? Notes { get; set; }
    }

    public class StartSessionResponseDto
    {
        public int SessionId { get; set; }
        public DateTime StartedAt { get; set; }
        public string Status { get; set; } = string.Empty;

        // true, если вернули уже существующую сессию (а не создали новую)
        public bool ReusedExisting { get; set; }

        // Прогресс
        public int TotalItems { get; set; }
        public int CountedItems { get; set; }

        public List<InventoryItemDto> Items { get; set; } = new();
    }

    // ═══════════════════════════════════════════════════════════════
    // СИНХРОНИЗАЦИЯ ПОДСЧЁТОВ
    // ═══════════════════════════════════════════════════════════════

    public class SyncCountItemDto
    {
        [Required]
        public int ItemId { get; set; }

        // Фактически посчитанное количество. Обязательно ≥ 0.
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Количество не может быть отрицательным")]
        public decimal ActualQuantity { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }
    }

    public class SyncCountsRequestDto
    {
        [Required]
        [MinLength(1, ErrorMessage = "Передайте хотя бы одну позицию")]
        public List<SyncCountItemDto> Items { get; set; } = new();
    }

    public class SyncWarningDto
    {
        public int ItemId { get; set; }
        public int MaterialVariantId { get; set; }
        public string MaterialName { get; set; } = string.Empty;

        public decimal ExpectedQuantity { get; set; }         // снимок на старте
        public decimal CurrentStockQuantity { get; set; }     // сейчас в системе
        public int MovementsSinceStart { get; set; }

        // Человекочитаемое сообщение — Android может показать как есть
        public string Message { get; set; } = string.Empty;
    }

    public class SyncCountsResponseDto
    {
        public int UpdatedCount { get; set; }
        public int TotalItems { get; set; }
        public int CountedItems { get; set; }

        // Обновлённые позиции (те, что были в запросе)
        public List<InventoryItemDto> Items { get; set; } = new();

        // Предупреждения по движениям, случившимся во время ревизии
        // (вариант B: не блокируем, но предупреждаем)
        public List<SyncWarningDto> Warnings { get; set; } = new();
    }

    public class ActiveSessionResponseDto
    {
        public bool HasActiveSession { get; set; }
        public int? SessionId { get; set; }
        public DateTime? StartedAt { get; set; }
        public int TotalItems { get; set; }
        public int CountedItems { get; set; }
    }

    public class SessionHistoryDto
    {
        public int SessionId { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? EmployeeName { get; set; }
        public int TotalItems { get; set; }
        public int CountedItems { get; set; }

        // Краткая сводка для истории
        public int SurplusCount { get; set; }
        public int ShortageCount { get; set; }
        public decimal NetDifferenceAmount { get; set; }
    }
}