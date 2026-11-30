using System;
using System.IO;

namespace DoorFactoryWebApp.Services
{
    public class FileLoggerService : ILoggerService
    {
        private readonly string _logsRoot;

        public FileLoggerService()
        {
            _logsRoot = Path.Combine(Directory.GetCurrentDirectory(), "logs");
            if (!Directory.Exists(_logsRoot))
                Directory.CreateDirectory(_logsRoot);
        }

        private void WriteLog(string level, string message, LogCategory category, Exception? ex = null)
        {
            try
            {
                // Подпапка по категории: logs/actions/, logs/errors/, logs/testing/, logs/general/
                var categoryFolder = Path.Combine(_logsRoot, category.ToString().ToLowerInvariant());
                if (!Directory.Exists(categoryFolder))
                    Directory.CreateDirectory(categoryFolder);

                var date = DateTime.Now.ToString("yyyy-MM-dd");
                var fileName = $"{category.ToString().ToLowerInvariant()}_{date}.log";
                var filePath = Path.Combine(categoryFolder, fileName);

                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                var logMessage = $"[{timestamp}] [{level}] {message}";

                if (ex != null)
                {
                    logMessage += $"\n  Exception: {ex.GetType().Name}: {ex.Message}\n  StackTrace: {ex.StackTrace}";
                }

                File.AppendAllText(filePath, logMessage + Environment.NewLine);

                // Дублируем в консоль
                Console.WriteLine(logMessage);
            }
            catch
            {
                // Логирование не должно валить приложение
            }
        }

        public void LogInfo(string message, LogCategory category = LogCategory.General)
            => WriteLog("INFO", message, category);

        public void LogWarning(string message, LogCategory category = LogCategory.General)
            => WriteLog("WARN", message, category);

        public void LogError(string message, Exception? ex = null, LogCategory category = LogCategory.General)
            => WriteLog("ERROR", message, category, ex);

        public void LogDebug(string message, LogCategory category = LogCategory.General)
            => WriteLog("DEBUG", message, category);
    }
}