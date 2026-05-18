using LogicaAplicacion.Dtos.User;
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
    public IActionResult Create(AddUserDto dto)
    {
        try
        {
            _add.Ejecutar(new AddUserDto(0, dto.Name, dto.LastName, dto.Phone, dto.Email, dto.Password, dto.Username,
                dto.Role));
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}