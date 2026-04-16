using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AppWeb.Filters;

public class Admin : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.Session.GetString("Role") != "Administrator")
            context.Result = new RedirectToActionResult("index", "Home", null);
    }
}