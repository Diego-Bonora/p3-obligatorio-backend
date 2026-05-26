using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.Audits;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class AuditController : ControllerBase
{
    private readonly ICUGetAll<ListAuditDto> _getAllAudits;

    public AuditController(ICUGetAll<ListAuditDto> getAllAudits)
    {
        _getAllAudits = getAllAudits;
    }

    [HttpGet]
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
}