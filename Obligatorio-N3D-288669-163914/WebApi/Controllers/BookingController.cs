using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.Booking;
using LogicaAplicacion.Dtos.CelestialObject;
using LogicaAplicacion.Dtos.Loan;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebApi.Filters;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class BookingController : ControllerBase
{
    private readonly ICUAdd<AddBookingDto> _addBooking;
    private readonly ICUEvaluate<EvaluateBookingDto, AIEvaluationResultDto> _evaluateBooking;
    private readonly ICUGetAllById<ListActiveLoanDto> _getActiveLoans;
    private readonly ICUGetAll<ListCelestialObjectDto> _getCelestialObjects;
    private readonly ICUGetAll<ListCelestialObjectRankingDto> _getCelestialObjectRanking; 

    public BookingController(
        ICUAdd<AddBookingDto> addBooking,
        ICUEvaluate<EvaluateBookingDto, AIEvaluationResultDto> evaluateBooking,
        ICUGetAllById<ListActiveLoanDto> getActiveLoans,
        ICUGetAll<ListCelestialObjectRankingDto> getCelestialObjectRanking,
        ICUGetAll<ListCelestialObjectDto> getCelestialObjects)
    
    {
        _addBooking = addBooking;
        _evaluateBooking = evaluateBooking;
        _getActiveLoans = getActiveLoans;
        _getCelestialObjects = getCelestialObjects;
        _getCelestialObjectRanking = getCelestialObjectRanking;

    }

    [HttpGet("loans")]
    [Loged][Member]
    public IActionResult GetActiveLoans()
    {
        try
        {
            var memberId = int.Parse(User.FindFirst(ClaimTypes.Sid)!.Value);
            return Ok(_getActiveLoans.Ejecutar(memberId));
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

    [HttpGet("celestialobjects")]
    [Loged][Member] 
    public IActionResult GetCelestialObjects()
    {
        try
        {
            return Ok(_getCelestialObjects.Ejecutar());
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

    [HttpPost("evaluate")]
    [Loged][Member]
    public IActionResult Evaluate([FromBody] EvaluateBookingDto dto)
    {
        try
        {
            var result = _evaluateBooking.Ejecutar(dto);
            return Ok(result);
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (LogicaNegocioException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new Error(500, "Error interno del servidor"));  
        }
    }

    [HttpPost]
    [Loged][Member]
    public IActionResult Add([FromBody] AddBookingDto dto)
    {
        try
        {
            _addBooking.Ejecutar(dto);
            return StatusCode(201, "Observación registrada correctamente");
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
    [HttpGet("ranking")]
    [Loged]                                                                                                                                                                                                                          
    public IActionResult GetCelestialObjectRanking()
    {
        try                                                                                                                                                                                                                          
        {
            return Ok(_getCelestialObjectRanking.Ejecutar());                                                                                                                                                                        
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
