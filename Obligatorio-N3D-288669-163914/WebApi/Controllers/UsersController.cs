using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;
using WebApi.Filters;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly ICUAdd<AddUserDto> _add;
    private readonly ICUGetAll<ListCoordinatorDto> _getAllCoordinators;
    private readonly ICUGetAll<ListMemberDto> _getAllMembers;

    public UsersController(ICUAdd<AddUserDto> add, ICUGetAll<ListMemberDto> getAllMembers,
        ICUGetAll<ListCoordinatorDto> getAllCoordinators)
    {
        _add = add;
        _getAllMembers = getAllMembers;
        _getAllCoordinators = getAllCoordinators;
    }

    [HttpGet("members")]
    [Loged][Coordinator]  
    public IActionResult GetAllMembers()
    {
        try
        {
            return Ok(_getAllMembers.Ejecutar());
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (Exception)
        {
            return StatusCode(500, new Error(500, "Error interno del servidor"));
        }
    }

    [HttpPost]
    [Loged][Admin]
    public IActionResult Add([FromBody] AddUserDto dto)
    {
        try
        {
            _add.Ejecutar(new AddUserDto(0, dto.Name, dto.LastName, dto.Phone, dto.Email, dto.Password, dto.Username,
                dto.Role));
            return StatusCode(201, "Usuario creado correctamente");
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

    [HttpGet("coordinators")]
    [Loged][Admin]
    public IActionResult GetAllCoordinators()
    {
        try
        {
            return Ok(_getAllCoordinators.Ejecutar());
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (Exception)
        {
            return StatusCode(500, new Error(500, "Error interno del servidor"));
        }
    }
}