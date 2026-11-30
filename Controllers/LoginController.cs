using DoorFactoryWebApp.Data;
using DoorFactoryWebApp.Models.Entities;
using DoorFactoryWebApp.Services;
using DoorFactoryWebApp.Utils;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoorFactoryWebApp.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Если уже авторизован, перенаправляем на главную
            if (HttpContext.Session.GetString("IsAuthenticated") == "true")
                return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Authenticate(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Введите логин и пароль";
                return View("Index");
            }

            var account = await _context.Accounts
                .Include(a => a.Employee)
                .Include(a => a.Role) // <-- загружаем роль
                .FirstOrDefaultAsync(a => a.Username == username);

            if (account == null)
            {
                ViewBag.Error = "Неверный логин или пароль";
                return View("Index");
            }

            if (!PasswordHasher.VerifyPassword(password, account.PasswordHash))
            {
                ViewBag.Error = "Неверный логин или пароль";
                return View("Index");
            }

            HttpContext.Session.SetString("SessionId", Guid.NewGuid().ToString());
            // Успешный вход
            HttpContext.Session.SetString("IsAuthenticated", "true");
            HttpContext.Session.SetString("Username", account.Username);
            HttpContext.Session.SetString("EmployeeName", account.Employee?.FullName ?? "Unknown");
            HttpContext.Session.SetString("EmployeeId", account.EmployeeId.ToString());
            // Сохраняем ИМЯ роли (для проверки в атрибутах и меню)
            HttpContext.Session.SetString("UserRoleName", account.Role?.Name ?? "");

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
