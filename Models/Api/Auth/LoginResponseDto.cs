namespace DoorFactoryWebApp.Models.Api.Auth
{
    // Ответ POST /api/v1/auth/login
    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }       // UTC

        // Данные о пользователе — Android-клиенту понадобятся
        // для отображения «вы вошли как ...» и скрытия/показа разделов.
        public int AccountId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public int EmployeeId { get; set; }
        public string EmployeeFullName { get; set; } = string.Empty;
    }
}