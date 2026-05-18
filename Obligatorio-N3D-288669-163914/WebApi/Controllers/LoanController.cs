using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class LoanController : ControllerBase
{
    private readonly ICUAdd<AddLoanDto> _addLoan;
    private readonly ICUGetById<EditEquipmentDto> _getEquipmentById;

    public LoanController(
        ICUAdd<AddLoanDto> addLoan,
        ICUGetById<EditEquipmentDto> getEquipmentById)
    {
        _addLoan = addLoan;
        _getEquipmentById = getEquipmentById;
    }

    [HttpPost]
    public IActionResult Create(AddLoanDto dto)
    {
        try
        {
            _addLoan.Ejecutar(dto);
            return Ok();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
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
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}