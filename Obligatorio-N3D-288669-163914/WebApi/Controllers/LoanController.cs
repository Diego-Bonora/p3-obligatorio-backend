using System.Security.Claims;
using Infraestructura.Excepciones;
using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;
using WebApi.Filters;

namespace WebApi.Controllers;

[Route("api/v1/[controller]")]
[ApiController]
public class LoanController : ControllerBase
{
    private readonly ICUWithLog<AddLoanDto> _addLoan;
    private readonly ICUGetAll<ListLoanDto> _getAllLoans;
    private readonly ICUGetById<EditEquipmentDto> _getEquipmentById;
    private readonly ICUGetAllById<ListMemberByTelescopeDto> _getMembersByTelescope;  
    private readonly ICUWithLog<int> _returnLoan;
    private readonly ICUGetAllById<ListLoanDto> _getLoansByCoordinator;  
    private readonly ICUGetById<ListLoanDto> _getLoanById;  
    private readonly ICUGetAllByFilter<LoanByDateFilterDto, ListLoanByMemberDto> _getLoansByMemberAndDate; 
    

    public LoanController(
        ICUWithLog<AddLoanDto> addLoan,
        ICUGetById<EditEquipmentDto> getEquipmentById,
        ICUGetAll<ListLoanDto> getAllLoans,
        ICUGetAllById<ListLoanDto> getLoansByCoordinator,
        ICUGetAllById<ListMemberByTelescopeDto> getMembersByTelescope,
        ICUWithLog<int> returnLoan,
        ICUGetById<ListLoanDto> getLoanById,
        ICUGetAllByFilter<LoanByDateFilterDto, ListLoanByMemberDto> getLoansByMemberAndDate )
    {
        _addLoan = addLoan;
        _getEquipmentById = getEquipmentById;
        _getAllLoans = getAllLoans;
        _getLoansByCoordinator = getLoansByCoordinator; 
        _returnLoan = returnLoan;
        _getLoanById = getLoanById; 
        _getLoansByMemberAndDate = getLoansByMemberAndDate;
        _getMembersByTelescope = getMembersByTelescope;

    }

    [HttpPost]
    [Loged][Coordinator]
    public IActionResult Add([FromBody] AddLoanDto dto)
    {
        try
        {
            var coordinator = User.FindFirst(ClaimTypes.Name)!.Value; 
            _addLoan.Ejecutar(dto, coordinator);
            return StatusCode(201, "Préstamo creado correctamente");
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (UnauthorizedException ex)
        {
            return StatusCode(403, new { message = ex.Message }); 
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

    [HttpGet]
    [Loged][AdminOrCoordinator]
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
    [Loged][Coordinator]
    public IActionResult Return(int id)
    {
        try
        {
            var coordinator = User.FindFirst(ClaimTypes.Name)!.Value; 
            _returnLoan.Ejecutar(id, coordinator);
            return Ok("Préstamo devuelto correctamente");
        }
        catch (InfraestructuraExcepcion ex)
        {
            return StatusCode(ex.StatusCode(), ex.Error());
        }
        catch (UnauthorizedException ex)
        {
            return StatusCode(403, new { message = ex.Message }); 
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

    [HttpGet("availability/{id}")]
    [Loged][Coordinator]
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
            return BadRequest(new { message = ex.Message }); 
        }
        catch (Exception)
        {
            return StatusCode(500, new Error(500, "Error interno del servidor"));
        }
    }
    [HttpGet("coordinator/{coordinatorId}")]
    [Loged][Admin]  
  public IActionResult GetByCoordinator(int coordinatorId)                                                                                                                                                                         
  {                                                       
      try                                                                                                                                                                                                                          
      {           
          return Ok(_getLoansByCoordinator.Ejecutar(coordinatorId));                                                                                                                                                               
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
    [Loged][Admin] 
    public IActionResult GetById(int id)
    {                                                                                                                                                                                                                                
        try                                     
        {                                                                                                                                                                                                                            
            return Ok(_getLoanById.Ejecutar(id));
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
    
    [HttpGet("member")]
  [Loged][Member]
  public IActionResult GetByMemberAndDate([FromQuery] int month, [FromQuery] int year)                                                                                                                                             
  {                                                                                                                                                                                                                                
      try                                                                                                                                                                                                                          
      {                                                                                                                                                                                                                            
          var memberId = int.Parse(User.FindFirst(ClaimTypes.Sid)!.Value);
          var filter = new LoanByDateFilterDto(memberId, month, year);                                                                                                                                                             
          return Ok(_getLoansByMemberAndDate.Ejecutar(filter));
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
    [HttpGet("telescope/{telescopeId}/members")]                                                                                                                         
    [Loged][AdminOrCoordinator]                
    public IActionResult GetMembersByTelescope(int telescopeId)                                                                                                          
    {                                       
        try                                                                                                                                                              
        {                                                                                                                                                                
            return Ok(_getMembersByTelescope.Ejecutar(telescopeId));                                                                                                     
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