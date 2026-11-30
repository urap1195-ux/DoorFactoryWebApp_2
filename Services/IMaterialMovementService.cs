using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public interface IMaterialMovementService
    {
        Task<IEnumerable<MaterialMovement>> GetAllAsync();
        Task<MaterialMovement?> GetByIdAsync(int id);
        Task<MaterialMovement> CreateAsync(MaterialMovementCreateViewModel model);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<decimal> GetCurrentStockAsync(int materialVariantId);

        // НОВОЕ: пагинация + фильтры
        Task<(IEnumerable<MaterialMovement> Items, int TotalCount)> GetPagedAsync(
            string? searchTerm = null,
            MovementType? movementType = null,
            int? materialVariantId = null,
            int? manufacturerId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            int page = 1,
            int pageSize = 20);
    }
}