namespace DoorFactoryWebApp.Models.ViewModels
{
    /// <summary>
    /// Счётчики распределения материалов по статусам остатка.
    /// Используются для плашки-сводки над отчётом.
    /// Считаются ДО применения фильтра stockStatus,
    /// но ПОСЛЕ остальных фильтров.
    /// </summary>
    public class StockCounts
    {
        public int Total { get; set; }
        public int Critical { get; set; }     // Остаток < Мин. остаток
        public int Warning { get; set; }      // Остаток == Мин. остаток
        public int Ok { get; set; }           // Остаток > Мин. остаток
        public int NoMinimum { get; set; }    // MinStockQuantity == null
    }
}