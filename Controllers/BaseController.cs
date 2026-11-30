using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace DoorFactoryWebApp.Controllers
{
    public class BaseController : Controller
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            base.OnActionExecuting(context);

            // Устанавливаем по умолчанию (чтобы не было null)
            ViewBag.IsAdmin = false;

            var controllerName = context.Controller.GetType().Name;
            if (controllerName != "LoginController" &&
                HttpContext.Session.GetString("IsAuthenticated") != "true")
            {
                context.Result = RedirectToAction("Index", "Login");
                return;
            }

            // Если авторизован, определяем роль по имени
            var roleName = HttpContext.Session.GetString("UserRoleName");
            ViewBag.RoleName = roleName;
            ViewBag.IsAdmin = roleName == "Admin";
            ViewBag.IsAuthenticated = true;
        }
    }
}
