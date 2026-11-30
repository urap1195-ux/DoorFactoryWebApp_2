using Microsoft.AspNetCore.Mvc;
using DoorFactoryWebApp.Attributes;

namespace DoorFactoryWebApp.Controllers
{
    [AuthorizeRoleName("Admin")] //Атрибут доступа согласно роли
    public class AdminController : BaseController
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}