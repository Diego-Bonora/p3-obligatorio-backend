using AppWeb.Filters;
using AppWeb.Models.User;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb.Controllers;

public class UsersController : Controller
{
    private readonly ICUAdd<AddUserDto> _add;

    public UsersController(ICUAdd<AddUserDto> add)
    {
        _add = add;
    }

    public IActionResult Index()
    {
        return View();
    }

    [Loged]
    [Admin]
    public IActionResult Add()
    {
        ViewBag.Roles = new List<string> { "Administrator", "Coordinator", "Member" };
        return View();
    }

    [HttpPost]
    public IActionResult Add(VMUsuario vm)
    {
        try
        {
            var dto = new AddUserDto(0, vm.Name, vm.LastName, vm.Phone, vm.Email, vm.Password, vm.Username, vm.Role);
            _add.Ejecutar(dto);
            return RedirectToAction("Index", "Home");
        }
        catch (Exception ex)
        {
            ViewBag.Roles = new List<string> { "Administrator", "Coordinator", "Member" };
            ViewBag.Error = ex.Message;
            return View(User);
        }
    }
}