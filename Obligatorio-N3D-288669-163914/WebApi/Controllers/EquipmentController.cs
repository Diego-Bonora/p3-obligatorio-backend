using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.Equipment;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;
using WebApi.Filters;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class EquipmentController : ControllerBase
{
    private readonly ICUAdd<AddEquipmentDto> _add;
    private readonly ICUDelete _delete;
    private readonly ICUGetAll<ListEquipmentDto> _getAll;
    private readonly ICUGetById<EditEquipmentDto> _getById;
    private readonly ICUUpdate<EditEquipmentDto> _update;

    public EquipmentController(
        ICUAdd<AddEquipmentDto> add,
        ICUGetAll<ListEquipmentDto> getAll,
        ICUGetById<EditEquipmentDto> getById,
        ICUUpdate<EditEquipmentDto> update,
        ICUDelete delete)
    {
        _add = add;
        _getAll = getAll;
        _getById = getById;
        _update = update;
        _delete = delete;
    }

    [HttpGet]
    [Loged][AdminOrCoordinator]
    public IActionResult GetAll()
    {
        try
        {
            var equipments = _getAll.Ejecutar();
            if (!equipments.Any()) return NoContent();
            return Ok(equipments);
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

    [HttpGet("{id}")]
    [Loged][AdminOrCoordinator]
    public IActionResult GetById(int id)
    {
        try
        {
            var equipment = _getById.Ejecutar(id);
            return Ok(equipment);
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

    [HttpPost]
    [Loged][Admin]
    public IActionResult Add([FromBody] AddEquipmentDto dto)
    {
        try
        {
            _add.Ejecutar(dto);
            return StatusCode(201, "Equipo creado correctamente");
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

    [HttpPut("{id}")]
    [Loged][Admin]
    public IActionResult Update(int id, [FromBody] EditEquipmentDto dto)
    {
        try
        {
            _update.Ejecutar(dto);
            return Ok();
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

    [HttpDelete("{id}")]
    [Loged][Admin]
    public IActionResult Delete(int id)
    {
        try
        {
            _delete.Ejecutar(id);
            return Ok();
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