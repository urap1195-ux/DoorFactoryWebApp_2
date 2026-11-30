using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Api.Inventory;
using DoorFactoryWebApp.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Transactions;

namespace DoorFactoryWebApp.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<InventoryService> _logger;

        public InventoryService(ApplicationDbContext context, ILogger<InventoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ═══════════════════════════════════════════════════════════
        // СТАРТ СЕССИИ
        // ═══════════════════════════════════════════════════════════
        public async Task<StartSessionResponseDto> StartSessionAsync(
            int employeeId, StartSessionRequestDto request)
        {
            // 1. Ищем активную сессию
            var active = await _context.InventorySessions
                .FirstOrDefaultAsync(s => s.EmployeeId == employeeId
                                          && s.Status == InventorySessionStatus.InProgress);

            if (active != null)
            {
                if (!request.StartNew)
                {
                    // Возвращаем существующую
                    return await BuildStartResponseAsync(active.InventorySessionId, reusedExisting: true);
                }

                // Отменяем старую
                active.Status = InventorySessionStatus.Cancelled;
                active.CompletedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Сессия ревизии {SessionId} отменена (заменена новой)",
                    active.InventorySessionId);
            }

            // 2. Создаём новую сессию
            var session = new InventorySession
            {
                EmployeeId = employeeId,
                StartedAt = DateTime.UtcNow,
                Status = InventorySessionStatus.InProgress,
                Notes = request.Notes
            };
            _context.InventorySessions.Add(session);
            await _context.SaveChangesAsync();

            // 3. Snapshot: копируем StockQuantity всех материалов
            var variants = await _context.MaterialVariants
                .AsNoTracking()
                .Select(v => new { v.MaterialVariantId, v.StockQuantity })
                .ToListAsync();

            var items = variants.Select(v => new InventoryItem
            {
                InventorySessionId = session.InventorySessionId,
                MaterialVariantId = v.MaterialVariantId,
                ExpectedQuantity = v.StockQuantity
            }).ToList();

            _context.InventoryItems.AddRange(items);
            await _context.SaveChangesAsync();

            _logger.LogInformation(
                "Сессия ревизии {SessionId} создана: сотрудник={EmployeeId}, позиций={Count}",
                session.InventorySessionId, employeeId, items.Count);

            return await BuildStartResponseAsync(session.InventorySessionId, reusedExisting: false);
        }

        private async Task<StartSessionResponseDto> BuildStartResponseAsync(
            int sessionId, bool reusedExisting)
        {
            var session = await _context.InventorySessions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.InventorySessionId == sessionId)
                ?? throw new KeyNotFoundException($"Сессия с ID {sessionId} не найдена");

            var items = await LoadItemDtosAsync(sessionId);

            return new StartSessionResponseDto
            {
                SessionId = session.InventorySessionId,
                StartedAt = session.StartedAt,
                Status = session.Status.ToString(),
                ReusedExisting = reusedExisting,
                TotalItems = items.Count,
                CountedItems = items.Count(i => i.ActualQuantity.HasValue),
                Items = items
            };
        }

        // ═══════════════════════════════════════════════════════════
        // СИНХРОНИЗАЦИЯ ПОДСЧЁТОВ
        // ═══════════════════════════════════════════════════════════
        public async Task<SyncCountsResponseDto> SyncCountsAsync(
            int sessionId, int employeeId, SyncCountsRequestDto request)
        {
            var session = await _context.InventorySessions
                .FirstOrDefaultAsync(s => s.InventorySessionId == sessionId)
                ?? throw new KeyNotFoundException($"Сессия с ID {sessionId} не найдена");

            if (session.EmployeeId != employeeId)
                throw new UnauthorizedAccessException("Эта сессия принадлежит другому сотруднику");

            if (session.Status != InventorySessionStatus.InProgress)
                throw new InvalidOperationException(
                    $"Сессия уже {session.Status} — синхронизация невозможна");

            // 1. Загружаем items сессии разом
            var sessionItems = await _context.InventoryItems
                .Where(i => i.InventorySessionId == sessionId)
                .ToDictionaryAsync(i => i.InventoryItemId);

            // 2. Валидация и обновление
            var requestIds = request.Items.Select(x => x.ItemId).ToList();

            // Проверяем, что все itemId из запроса существуют в этой сессии
            var missing = requestIds.Where(id => !sessionItems.ContainsKey(id)).ToList();
            if (missing.Any())
                throw new ArgumentException(
                    $"Позиции не найдены в этой сессии: {string.Join(", ", missing)}");

            var now = DateTime.UtcNow;

            foreach (var syncItem in request.Items)
            {
                var item = sessionItems[syncItem.ItemId];
                item.ActualQuantity = syncItem.ActualQuantity;
                item.CountedAt = now;
                item.Notes = syncItem.Notes;
            }

            await _context.SaveChangesAsync();

            // 3. Предупреждения о движениях, случившихся во время ревизии
            var warnings = await BuildMovementWarningsAsync(sessionId, session.StartedAt);

            // 4. Возврат
            var allItems = await LoadItemDtosAsync(sessionId);
            var updatedItems = allItems.Where(i => requestIds.Contains(i.ItemId)).ToList();

            _logger.LogInformation(
                "Синхронизация сессии {SessionId}: обновлено {Updated}, предупреждений {Warnings}",
                sessionId, request.Items.Count, warnings.Count);

            return new SyncCountsResponseDto
            {
                UpdatedCount = request.Items.Count,
                TotalItems = allItems.Count,
                CountedItems = allItems.Count(i => i.ActualQuantity.HasValue),
                Items = updatedItems,
                Warnings = warnings
            };
        }

        // ═══════════════════════════════════════════════════════════
        // ВСПОМОГАТЕЛЬНЫЕ
        // ═══════════════════════════════════════════════════════════

        private async Task<List<InventoryItemDto>> LoadItemDtosAsync(int sessionId)
        {
            return await _context.InventoryItems
                .AsNoTracking()
                .Where(i => i.InventorySessionId == sessionId)
                .OrderBy(i => i.MaterialVariant.WarehouseSection!.Name)
                .ThenBy(i => i.MaterialVariant.StorageLocation)
                .ThenBy(i => i.MaterialVariant.Name)
                .Select(i => new InventoryItemDto
                {
                    ItemId = i.InventoryItemId,
                    MaterialVariantId = i.MaterialVariantId,
                    MaterialName = i.MaterialVariant.Name,
                    Article = i.MaterialVariant.Article,
                    Specification = i.MaterialVariant.Specification,
                    MaterialTypeName = i.MaterialVariant.MaterialType != null
                        ? i.MaterialVariant.MaterialType.Name : null,
                    CategoryName = i.MaterialVariant.MaterialType != null
                        && i.MaterialVariant.MaterialType.Category != null
                        ? i.MaterialVariant.MaterialType.Category.Name : null,
                    UnitShortName = i.MaterialVariant.MaterialType != null
                        && i.MaterialVariant.MaterialType.Unit != null
                        ? i.MaterialVariant.MaterialType.Unit.ShortName : null,
                    WarehouseSectionName = i.MaterialVariant.WarehouseSection != null
                        ? i.MaterialVariant.WarehouseSection.Name : null,
                    StorageLocation = i.MaterialVariant.StorageLocation,
                    ExpectedQuantity = i.ExpectedQuantity,
                    CurrentStockQuantity = i.MaterialVariant.StockQuantity,
                    MinStockQuantity = i.MaterialVariant.MinStockQuantity,
                    ActualQuantity = i.ActualQuantity,
                    CountedAt = i.CountedAt,
                    Notes = i.Notes
                })
                .ToListAsync();
        }

        private async Task<List<SyncWarningDto>> BuildMovementWarningsAsync(
            int sessionId, DateTime sessionStartedAt)
        {
            // 1. Все материалы сессии
            var sessionVariantIds = await _context.InventoryItems
                .Where(i => i.InventorySessionId == sessionId)
                .Select(i => new { i.InventoryItemId, i.MaterialVariantId, i.ExpectedQuantity })
                .ToListAsync();

            var variantIds = sessionVariantIds.Select(x => x.MaterialVariantId).ToList();
            if (!variantIds.Any())
                return new List<SyncWarningDto>();

            // 2. Движения по этим материалам с момента старта сессии
            var movements = await _context.MaterialMovements
                .Where(m => variantIds.Contains(m.MaterialVariantId)
                            && m.MovementDate > sessionStartedAt)
                .GroupBy(m => m.MaterialVariantId)
                .Select(g => new { VariantId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.VariantId, x => x.Count);

            if (movements.Count == 0)
                return new List<SyncWarningDto>();

            // 3. Собираем warnings
            var result = new List<SyncWarningDto>();

            var materials = await _context.MaterialVariants
                .AsNoTracking()
                .Where(v => movements.Keys.Contains(v.MaterialVariantId))
                .ToDictionaryAsync(v => v.MaterialVariantId);

            foreach (var s in sessionVariantIds)
            {
                if (!movements.TryGetValue(s.MaterialVariantId, out var count))
                    continue;

                var material = materials.GetValueOrDefault(s.MaterialVariantId);
                if (material == null) continue;

                var current = material.StockQuantity;
                var diff = current - s.ExpectedQuantity;
                var sign = diff > 0 ? "+" : "";

                result.Add(new SyncWarningDto
                {
                    ItemId = s.InventoryItemId,
                    MaterialVariantId = s.MaterialVariantId,
                    MaterialName = material.Name,
                    ExpectedQuantity = s.ExpectedQuantity,
                    CurrentStockQuantity = current,
                    MovementsSinceStart = count,
                    Message = $"За время ревизии по материалу «{material.Name}» было {count} движ. " +
                              $"Остаток в системе изменился на {sign}{diff:N2}. " +
                              $"Возможно, стоит перепроверить."
                });
            }

            return result;
        }

        // ═══════════════════════════════════════════════════════════
        // ОТЧЁТ ПО РЕВИЗИИ
        // ═══════════════════════════════════════════════════════════
        public async Task<InventoryReportDto> GetReportAsync(int sessionId, int employeeId)
        {
            var session = await _context.InventorySessions
                .Include(s => s.Employee)
                .Include(s => s.Items)
                    .ThenInclude(i => i.MaterialVariant)
                        .ThenInclude(v => v.MaterialType)
                            .ThenInclude(mt => mt.Unit)
                .Include(s => s.Items)
                    .ThenInclude(i => i.MaterialVariant)
                        .ThenInclude(v => v.WarehouseSection)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.InventorySessionId == sessionId)
                ?? throw new KeyNotFoundException($"Сессия с ID {sessionId} не найдена");

            if (session.EmployeeId != employeeId)
                throw new UnauthorizedAccessException("Эта сессия принадлежит другому сотруднику");

            var report = new InventoryReportDto
            {
                SessionId = session.InventorySessionId,
                StartedAt = session.StartedAt,
                CompletedAt = session.CompletedAt,
                Status = session.Status.ToString(),
                EmployeeName = session.Employee?.FullName,
                TotalItems = session.Items.Count
            };

            foreach (var item in session.Items)
            {
                var variant = item.MaterialVariant;
                var dto = new InventoryReportItemDto
                {
                    ItemId = item.InventoryItemId,
                    MaterialVariantId = item.MaterialVariantId,
                    MaterialName = variant.Name,
                    Article = variant.Article,
                    UnitShortName = variant.MaterialType?.Unit?.ShortName,
                    WarehouseSectionName = variant.WarehouseSection?.Name,
                    StorageLocation = variant.StorageLocation,
                    ExpectedQuantity = item.ExpectedQuantity,
                    ActualQuantity = item.ActualQuantity,
                    Price = variant.Price,
                    MinStockQuantity = variant.MinStockQuantity,
                    Notes = item.Notes
                };

                if (item.ActualQuantity.HasValue)
                {
                    dto.Difference = item.ActualQuantity.Value - item.ExpectedQuantity;
                    dto.DifferenceAmount = dto.Difference * variant.Price;
                    dto.IsCritical = variant.MinStockQuantity.HasValue
                                     && item.ActualQuantity.Value < variant.MinStockQuantity.Value;

                    if (dto.Difference == 0)
                    {
                        dto.Status = InventoryReportItemStatus.Match;
                        report.MatchCount++;
                    }
                    else if (dto.Difference > 0)
                    {
                        dto.Status = InventoryReportItemStatus.Surplus;
                        report.SurplusCount++;
                        report.TotalSurplusAmount += dto.DifferenceAmount!.Value;
                    }
                    else
                    {
                        dto.Status = InventoryReportItemStatus.Shortage;
                        report.ShortageCount++;
                        report.TotalShortageAmount += Math.Abs(dto.DifferenceAmount!.Value);
                    }

                    if (dto.IsCritical) report.CriticalCount++;
                    report.CountedItems++;
                }
                else
                {
                    dto.Status = InventoryReportItemStatus.NotCounted;
                    report.NotCountedItems++;
                }

                report.Items.Add(dto);
            }

            report.NetDifferenceAmount = report.TotalSurplusAmount - report.TotalShortageAmount;

            return report;
        }

        // ═══════════════════════════════════════════════════════════
        // ПРИМЕНЕНИЕ КОРРЕКТИРОВОК
        // ═══════════════════════════════════════════════════════════
        public async Task<ApplyCorrectionsResponseDto> ApplyCorrectionsAsync(
            int sessionId, int employeeId, ApplyCorrectionsRequestDto request)
        {
            var session = await _context.InventorySessions
                .FirstOrDefaultAsync(s => s.InventorySessionId == sessionId)
                ?? throw new KeyNotFoundException($"Сессия с ID {sessionId} не найдена");

            if (session.EmployeeId != employeeId)
                throw new UnauthorizedAccessException("Эта сессия принадлежит другому сотруднику");

            if (session.Status != InventorySessionStatus.InProgress)
                throw new InvalidOperationException(
                    $"Сессия уже {session.Status} — применение корректировок невозможно");

            // Загружаем нужные позиции
            var items = await _context.InventoryItems
                .Include(i => i.MaterialVariant)
                .Where(i => i.InventorySessionId == sessionId && request.ItemIds.Contains(i.InventoryItemId))
                .ToListAsync();

            if (items.Count != request.ItemIds.Count)
                throw new ArgumentException("Некоторые позиции не найдены в этой сессии");

            var notCounted = items.Where(i => !i.ActualQuantity.HasValue).ToList();
            if (notCounted.Any())
                throw new InvalidOperationException(
                    $"Нельзя применить непосчитанные позиции: {string.Join(", ", notCounted.Select(i => i.InventoryItemId))}");

            var response = new ApplyCorrectionsResponseDto
            {
                SessionId = sessionId,
                AppliedCount = items.Count
            };

            var now = DateTime.UtcNow;

            // Используем транзакцию, чтобы либо всё применилось, либо ничего
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                foreach (var item in items)
                {
                    var variant = item.MaterialVariant;
                    var actual = item.ActualQuantity!.Value;
                    var diff = actual - item.ExpectedQuantity;

                    // Если расхождения нет — корректировку не создаём
                    if (diff == 0)
                    {
                        response.SkippedZeroDiff++;
                        continue;
                    }

                    // 1. Создаём движение
                    var movement = new MaterialMovement
                    {
                        MaterialVariantId = item.MaterialVariantId,
                        MovementType = MovementType.Adjustment,
                        Quantity = actual,
                        UnitPrice = variant.Price,
                        TotalCost = actual * variant.Price,
                        MovementDate = now,
                        Notes = $"Корректировка по ревизии #{sessionId}. {item.Notes}".Trim(),
                        InventorySessionId = sessionId,
                        ReceivedByEmployeeId = employeeId,
                        IsNewMaterial = false
                    };
                    _context.MaterialMovements.Add(movement);
                    response.MovementsCreated++;

                    // 2. Обновляем остатки материала
                    variant.StockQuantity = actual;
                    variant.TotalCost = actual * variant.Price;
                }

                // 3. Завершаем сессию
                session.Status = InventorySessionStatus.Completed;
                session.CompletedAt = now;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            response.Status = session.Status.ToString();
            response.CompletedAt = now;

            _logger.LogInformation(
                "Ревизия {SessionId} применена: движений создано {Movements}, пропущено (diff=0) {Skipped}",
                sessionId, response.MovementsCreated, response.SkippedZeroDiff);

            return response;
        }

        public async Task<ActiveSessionResponseDto> GetActiveSessionAsync(int employeeId)
        {
            var active = await _context.InventorySessions
                .Include(s => s.Items)
                .Where(s => s.EmployeeId == employeeId && s.Status == InventorySessionStatus.InProgress)
                .OrderByDescending(s => s.StartedAt)
                .FirstOrDefaultAsync();

            if (active == null)
                return new ActiveSessionResponseDto { HasActiveSession = false };

            return new ActiveSessionResponseDto
            {
                HasActiveSession = true,
                SessionId = active.InventorySessionId,
                StartedAt = active.StartedAt,
                TotalItems = active.Items.Count,
                CountedItems = active.Items.Count(i => i.ActualQuantity.HasValue)
            };
        }

        public async Task<List<SessionHistoryDto>> GetHistoryAsync(int employeeId)
        {
            var sessions = await _context.InventorySessions
                .Include(s => s.Employee)
                .Include(s => s.Items)
                .Where(s => s.EmployeeId == employeeId && s.Status != InventorySessionStatus.InProgress)
                .OrderByDescending(s => s.StartedAt)
                .Take(50) // ограничим 50 последними
                .AsNoTracking()
                .ToListAsync();

            var history = new List<SessionHistoryDto>();

            foreach (var s in sessions)
            {
                var surplus = 0;
                var shortage = 0;
                decimal netDiff = 0;

                foreach (var item in s.Items)
                {
                    if (!item.ActualQuantity.HasValue) continue;

                    var diff = item.ActualQuantity.Value - item.ExpectedQuantity;
                    if (diff > 0) surplus++;
                    if (diff < 0) shortage++;

                    // Для истории считаем приблизительную сумму (без загрузки MaterialVariant.Price)
                    // В идеале нужно Include(i => i.MaterialVariant), но для простоты истории можно
                    // сделать это позже, если понадобится точная сумма.
                }

                history.Add(new SessionHistoryDto
                {
                    SessionId = s.InventorySessionId,
                    StartedAt = s.StartedAt,
                    CompletedAt = s.CompletedAt,
                    Status = s.Status.ToString(),
                    EmployeeName = s.Employee?.FullName,
                    TotalItems = s.Items.Count,
                    CountedItems = s.Items.Count(i => i.ActualQuantity.HasValue),
                    SurplusCount = surplus,
                    ShortageCount = shortage,
                    NetDifferenceAmount = netDiff // оставим 0 для списка, детали - в полном отчёте
                });
            }

            return history;
        }
    }
}