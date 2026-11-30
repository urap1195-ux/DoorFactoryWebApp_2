namespace DoorFactoryWebApp.Models.Entities
{
    public enum OrderStatus
    {
        InProcessing = 0,   // В обработке
        InProduction = 1,   // В производстве
        Ready = 2,          // Готов
        Shipped = 3,        // Отгружен
        Cancelled = 4       // Отменён
    }
}