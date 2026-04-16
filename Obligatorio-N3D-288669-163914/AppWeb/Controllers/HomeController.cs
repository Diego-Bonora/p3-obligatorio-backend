using System.Diagnostics;
using AppWeb.Filters;
using AppWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb.Controllers;

public class HomeController : Controller
{
    [Loged]
    public IActionResult Index()
    {
        var username = HttpContext.Session.GetString("User");
        ViewBag.Username = username;
        return View();
    }

    [Loged]
    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}