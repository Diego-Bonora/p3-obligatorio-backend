using AppWeb.Models.User;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb.Controllers.User;

public class UserController: Controller
{
    private ICULogin<LoginDto> _login;
    public UserController(ICULogin<LoginDto> login)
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
              LoginDto dto = new LoginDto(user.Username, user.Password);                                                                                                                                                           
              _login.Ejecutar(dto);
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

    }
