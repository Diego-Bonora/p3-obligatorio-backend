using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class LoanController : ControllerBase
{
    private readonly ICUAdd<AddLoanDto> _addLoan;
    private readonly ICUGetById<EditEquipmentDto> _getEquipmentById;
    private readonly ICUGetAll<ListLoanDto> _getAllLoans;
    private readonly ICUUpdate<int> _returnLoan;

    public LoanController(
        ICUAdd<AddLoanDto> addLoan,
        ICUGetById<EditEquipmentDto> getEquipmentById,
        ICUGetAll<ListLoanDto> getAllLoans,
        ICUUpdate<int> returnLoan)
    {
        _addLoan = addLoan;
        _getEquipmentById = getEquipmentById;
        _getAllLoans = getAllLoans;
        _returnLoan = returnLoan;
    }

    [HttpPost]
    public IActionResult Add([FromBody] AddLoanDto dto)
    {
        try
        {
            _addLoan.Ejecutar(dto);
            return StatusCode(201,"Préstamo creado correctamente");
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

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_getAllLoans.Ejecutar());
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

    [HttpPut("{id}/return")]
    public IActionResult Return(int id)
    {
        try
        {
            _returnLoan.Ejecutar(id);
            return Ok("Préstamo devuelto correctamente");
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

    [HttpGet("availability/{id}")]
    public IActionResult CheckAvailability(int id)
    {
        try
        {
            var equipment = _getEquipmentById.Ejecutar(id);
            if (equipment == null)
                return Ok(new { available = false });
            return Ok(new { available = equipment.Stock > 0 });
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