using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly ICUAdd<AddUserDto> _add;

    public UsersController(ICUAdd<AddUserDto> add)
    {
        _add = add;
    }

    [HttpPost]
    public IActionResult Add([FromBody] AddUserDto dto)
    {
        try
        {
            _add.Ejecutar(new AddUserDto(0, dto.Name, dto.LastName, dto.Phone, dto.Email, dto.Password, dto.Username,
                dto.Role));
            return StatusCode(201,"Usuario creado correctamente");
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