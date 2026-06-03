using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Filters;

public class AdminOrCoordinator : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true
            || (!context.HttpContext.User.IsInRole("Administrator")
                && !context.HttpContext.User.IsInRole("Coordinator")))
        {
            context.Result = new UnauthorizedResult();
        }
    }
}
