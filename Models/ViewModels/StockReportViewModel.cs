using System;

namespace DoorFactoryWebApp.Models.ViewModels
{
    public class StockReportViewModel
    {
        public int MaterialVariantId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Article { get; set; }
        public string? Specification { get; set; }
        public string? MaterialTypeName { get; set; }
        public string? CategoryName { get; set; }
        public string? WarehouseSectionName { get; set; }
        public string? SupplierName { get; set; }
        public string? ManufacturerName { get; set; }
        public decimal StockQuantity { get; set; }
        public int? MinStockQuantity { get; set; }
        public string? UnitShortName { get; set; }
        public decimal Price { get; set; }
        public decimal TotalCost { get; set; }
    }
}