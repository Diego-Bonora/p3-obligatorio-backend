using AppWeb.Models.User;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb.Controllers.Login;

public class LoginController : Controller
{
    private readonly ICULogin<LoginDto> _login;

    public LoginController(ICULogin<LoginDto> login)
    {
        _login = login;
    }


    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(VMLogin user)
    {
        try
        {
            var dto = new LoginDto(user.Username, user.Password);
            var loggedUser = _login.Ejecutar(dto);
            HttpContext.Session.SetString("User", user.Username);
            HttpContext.Session.SetString("Role", loggedUser.GetType().Name);
            return RedirectToAction("Index", "Home");
        }
        catch (UserNotFoundException ex)
        {
            ViewBag.Error = ex.Message;
            return View(user);
        }
        catch (PasswordIncorrectException ex)
        {
            ViewBag.Error = ex.Message;
            return View(user);
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return View(user);
        }
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}