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
    private readonly IJwtGenerator<LoginResponseDto> _jwtGenerator;

    public LoginController(ICULogin<LoginDto> login, IJwtGenerator<LoginResponseDto> jwtGenerator)
    {
        _login = login;
        _jwtGenerator = jwtGenerator;
    }

    [HttpPost]
    public IActionResult Login(LoginDto dto)
    {
        try
        {
            var user = _login.Ejecutar(dto);
            var response = new LoginResponseDto(user.Id, user.Username.Value, user.GetType().Name);
            var token = _jwtGenerator.Ejecutar(response);
            return Ok(new { token });
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (LogicaNegocioException ex)
        {
            return BadRequest(new { message = ex.Message });  
        }
        catch (Exception)
        {
            return StatusCode(500, new Error(500, "Error interno del servidor"));
        }
    }
}