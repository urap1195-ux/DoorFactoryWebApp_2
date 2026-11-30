using System.ComponentModel.DataAnnotations;

namespace DoorFactoryWebApp.Models.Api.Auth
{
    // Тело запроса POST /api/v1/auth/login
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "Логин обязателен")]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required(ErrorMessage = "Пароль обязателен")]
        [StringLength(100)]
        public string Password { get; set; } = string.Empty;
    }
}