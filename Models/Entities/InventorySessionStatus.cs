namespace DoorFactoryWebApp.Models.Entities
{
    public enum InventorySessionStatus
    {
        InProgress = 0,   // ревизия идёт
        Completed = 1,    // ревизия завершена и корректировки применены
        Cancelled = 2     // ревизия отменена (заброшена или заменена новой)
    }
}