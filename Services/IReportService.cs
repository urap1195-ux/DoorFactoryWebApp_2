using System.Collections.Generic;
using System.Threading.Tasks;
using DoorFactoryWebApp.Models.ViewModels;

namespace DoorFactoryWebApp.Services
{
    public interface IReportService
    {
        Task<IEnumerable<StockReportViewModel>> GetStockReportAsync(
            int? warehouseSectionId = null,
            int? materialCategoryId = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            string? searchTerm = null,
            string? stockStatus = null);

        /// <summary>
        /// Возвращает счётчики распределения материалов по статусам остатка.
        /// stockStatus здесь НЕ учитывается — считаем полное распределение
        /// по всем материалам, прошедшим основные фильтры.
        /// </summary>
        Task<StockCounts> GetStockCountsAsync(
            int? warehouseSectionId = null,
            int? materialCategoryId = null,
            int? materialTypeId = null,
            int? supplierId = null,
            int? manufacturerId = null,
            string? searchTerm = null);
    }
}