using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;
using ThinknextSoft.Dbcontext;

public class DynamicAuthorizeAttribute : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var db = context.HttpContext.RequestServices
            .GetService(typeof(AppDbcontext)) as AppDbcontext;

        var user = context.HttpContext.User;

        if (!user.Identity.IsAuthenticated)
        {
            context.Result = new RedirectToActionResult("Login", "Home", null);
            return;
        }

        var role = user.FindFirst(ClaimTypes.Role)?.Value;

        var controller = context.RouteData.Values["controller"]?.ToString();
        var action = context.RouteData.Values["action"]?.ToString();

        bool hasAccess = db.RoleAccess.Any(x =>
            x.RoleName == role &&
            x.ControllerName == controller &&
            x.ActionName == action &&
            x.IsActive);

        if (!hasAccess)
        {
            context.Result = new RedirectToActionResult("AccessDenied", "Home", null);
        }
    }
}
