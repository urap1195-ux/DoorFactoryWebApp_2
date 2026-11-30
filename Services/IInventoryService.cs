using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Api.Inventory;

namespace DoorFactoryWebApp.Services
{
    public interface IInventoryService
    {
        // Старт (или возврат существующей) сессии ревизии для сотрудника.
        Task<StartSessionResponseDto> StartSessionAsync(int employeeId, StartSessionRequestDto request);

        // Пакетная синхронизация подсчётов.
        Task<SyncCountsResponseDto> SyncCountsAsync(int sessionId, int employeeId, SyncCountsRequestDto request);

        Task<InventoryReportDto> GetReportAsync(int sessionId, int employeeId);
        Task<ApplyCorrectionsResponseDto> ApplyCorrectionsAsync(int sessionId, int employeeId, ApplyCorrectionsRequestDto request);
        Task<ActiveSessionResponseDto> GetActiveSessionAsync(int employeeId);
        Task<List<SessionHistoryDto>> GetHistoryAsync(int employeeId);
    }
}