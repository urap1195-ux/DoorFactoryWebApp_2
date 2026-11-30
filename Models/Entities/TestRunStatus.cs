namespace DoorFactoryWebApp.Models.Entities
{
    public enum TestRunStatus
    {
        InProgress = 0,  // прогон идёт
        Completed = 1,   // прогон завершён
        Aborted = 2      // прогон прерван
    }
}