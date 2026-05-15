using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class UsersController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}