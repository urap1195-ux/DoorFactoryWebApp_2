using System;

namespace DoorFactoryWebApp.Services
{
    public enum LogCategory
    {
        Actions,   // действия пользователей (info)
        Errors,    // ошибки и исключения
        Testing,   // прогоны тестов
        General    // прочее (совместимость)
    }

    public interface ILoggerService
    {
        void LogInfo(string message, LogCategory category = LogCategory.General);
        void LogWarning(string message, LogCategory category = LogCategory.General);
        void LogError(string message, Exception? ex = null, LogCategory category = LogCategory.General);
        void LogDebug(string message, LogCategory category = LogCategory.General);
    }
}