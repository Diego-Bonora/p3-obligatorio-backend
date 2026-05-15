using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class LoginController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}