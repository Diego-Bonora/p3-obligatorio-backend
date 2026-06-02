using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.Audits;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;
using WebApi.Filters;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class AuditController : ControllerBase
{
    private readonly ICUGetAll<ListAuditDto> _getAllAudits;
    private readonly ICUGetAllById<ListAuditDto> _getAuditsByLoan;

    public AuditController(ICUGetAll<ListAuditDto> getAllAudits, ICUGetAllById<ListAuditDto> getAuditsByLoan)
    {
        _getAllAudits = getAllAudits;
        _getAuditsByLoan = getAuditsByLoan;
    }

    [HttpGet]
    [Loged][Admin]
    public IActionResult GetAll()
    {
        try
        {
            return Ok(_getAllAudits.Ejecutar());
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

    [HttpGet("{loanId}/loan")]
    [Loged][Admin]
    public IActionResult GetByLoan(int loanId)
    {
        try
        {
            return Ok(_getAuditsByLoan.Ejecutar(loanId));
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