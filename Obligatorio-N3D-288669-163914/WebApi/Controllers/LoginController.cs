using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class LoginController : ControllerBase
{
    private readonly ICULogin<LoginDto> _login;

    public LoginController(ICULogin<LoginDto> login)
    {
        _login = login;
    }

    [HttpPost]
    public IActionResult Login(LoginDto dto)
    {
        try
        {
            var user = _login.Ejecutar(dto);
            var response = new LoginResponseDto(user.Id, user.Username.Value, user.GetType().Name);
            return Ok(response);
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (LogicaNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, new Error(500, "Error interno del servidor"));
        }
    }
}