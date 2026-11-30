using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace DoorFactoryWebApp.Attributes
{
    public class AuthorizeRoleNameAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string[] _allowedRoles;

        public AuthorizeRoleNameAttribute(params string[] roles)
        {
            _allowedRoles = roles;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var isAuthenticated = context.HttpContext.Session.GetString("IsAuthenticated") == "true";
            if (!isAuthenticated)
            {
                context.Result = new RedirectToActionResult("Index", "Login", null);
                return;
            }

            var roleName = context.HttpContext.Session.GetString("UserRoleName");
            if (string.IsNullOrEmpty(roleName) || !_allowedRoles.Contains(roleName))
            {
                // Сохраняем сообщение об ошибке в TempData
                var tempDataFactory = context.HttpContext.RequestServices.GetService<ITempDataDictionaryFactory>();
                if (tempDataFactory != null)
                {
                    var tempData = tempDataFactory.GetTempData(context.HttpContext);
                    tempData["Error"] = "У вас нет доступа к этому разделу.";
                }
                context.Result = new RedirectToActionResult("Index", "Home", null);
            }
        }
    }
}