using Microsoft.AspNetCore.Mvc;

namespace DoorFactoryWebApp.Controllers
{
    public class HomeController : BaseController
    {
        public IActionResult Index()
        {
            ViewBag.RoleName = HttpContext.Session.GetString("UserRoleName");
            return View();
        }
    }
}