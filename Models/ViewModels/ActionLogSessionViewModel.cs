using System;

namespace DoorFactoryWebApp.Models.ViewModels
{
    // Сводка по одной сессии пользователя (группировка логов по SessionId).
    public class ActionLogSessionViewModel
    {
        public Guid SessionId { get; set; }

        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? Username { get; set; }
        public string? RoleName { get; set; }

        public DateTime StartedAt { get; set; }
        public DateTime EndedAt { get; set; }

        public int ActionCount { get; set; }
        public int ErrorCount { get; set; }

        public TimeSpan Duration => EndedAt - StartedAt;
    }
}