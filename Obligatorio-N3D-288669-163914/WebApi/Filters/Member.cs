using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebApi.Filters;

public class Member : Attribute, IAuthorizationFilter
{
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        if (context.HttpContext.User.Identity?.IsAuthenticated != true)
        {                                       
            context.Result = new UnauthorizedResult();
            return;
        }                                                                                                                                                                                                                            
        if (!context.HttpContext.User.IsInRole("Member"))
        {                                                                                                                                                                                                                            
            context.Result = new ForbidResult();
        }         
    }
}
