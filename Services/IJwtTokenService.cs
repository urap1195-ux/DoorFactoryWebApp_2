using DoorFactoryWebApp.Models.Entities;

namespace DoorFactoryWebApp.Services
{
    public interface IJwtTokenService
    {
        // Генерирует JWT для аккаунта.
        // ВАЖНО: account.Role и account.Employee должны быть загружены (Include).
        // Возвращает токен и точное время его истечения (UTC).
        (string Token, DateTime ExpiresAt) GenerateToken(Account account);
    }
}