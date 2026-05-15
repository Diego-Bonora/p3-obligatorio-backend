using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

public class EquipmentsController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}