using System.Threading.Tasks;
using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Api.Auth;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Utils;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoorFactoryWebApp.Controllers.Api
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IJwtTokenService _jwtTokenService;

        public AuthController(ApplicationDbContext context, IJwtTokenService jwtTokenService)
        {
            _context = context;
            _jwtTokenService = jwtTokenService;
        }

        // POST /api/v1/auth/login
        // Публичный (без [Authorize]).
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            // Загружаем аккаунт с ролью и сотрудником.
            var account = await _context.Accounts
                .Include(a => a.Role)
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(a => a.Username == request.Username);

            // Одинаковый ответ на «нет такого пользователя» и «неверный пароль» —
            // чтобы не палить существующие логины.
            if (account == null)
                return Unauthorized(new { message = "Неверный логин или пароль" });

            if (!PasswordHasher.VerifyPassword(request.Password, account.PasswordHash))
                return Unauthorized(new { message = "Неверный логин или пароль" });

            // На всякий случай — не пускаем неактивных сотрудников.
            if (account.Employee != null && !account.Employee.IsActive)
                return Unauthorized(new { message = "Сотрудник деактивирован" });

            var (token, expiresAt) = _jwtTokenService.GenerateToken(account);

            return Ok(new LoginResponseDto
            {
                Token = token,
                ExpiresAt = expiresAt,
                AccountId = account.AccountId,
                Username = account.Username,
                RoleName = account.Role?.Name ?? string.Empty,
                EmployeeId = account.EmployeeId,
                EmployeeFullName = account.Employee?.FullName ?? string.Empty
            });
        }

        // GET /api/v1/auth/me
        // Проверка: работает только с валидным JWT.
        // Удобно для Android, чтобы проверить «токен ещё жив?» при запуске.
        [HttpGet("me")]
        [Authorize]
        public ActionResult<object> Me()
        {
            return Ok(new
            {
                accountId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                username = User.Identity?.Name,
                roleName = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value,
                employeeId = User.FindFirst("employeeId")?.Value,
                employeeName = User.FindFirst("employeeName")?.Value
            });
        }
    }
}