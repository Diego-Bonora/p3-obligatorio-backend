using LogicaAplicacion.Dtos.Equipment;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class EquipmentController : ControllerBase
    {
         private readonly ICUAdd<AddEquipmentDto> _add;
          private readonly ICUGetAll<ListEquipmentDto> _getAll;                                                                                                        
          private readonly ICUGetById<EditEquipmentDto> _getById;                                                                                                      
          private readonly ICUUpdate<EditEquipmentDto> _update;
          private readonly ICUDelete _delete;                                                                                                                          
                  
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
          public IActionResult GetAll()
          {
              try
              {                                                                                                                                                        
                  var equipments = _getAll.Ejecutar();
                  return Ok(equipments);                                                                                                                               
              }   
              catch (Exception ex)
              {
                  return BadRequest(ex.Message);
              }                                                                                                                                                        
          }
                                                                                                                                                                       
          [HttpGet("{id}")]
          public IActionResult GetById(int id)
          {
              try
              {
                  var equipment = _getById.Ejecutar(id);
                  return Ok(equipment);
              }                                                                                                                                                        
              catch (Exception ex)
              {                                                                                                                                                        
                  return BadRequest(ex.Message);
              }
          }

          [HttpPost]
          public IActionResult Create(AddEquipmentDto dto)
          {                                                                                                                                                            
              try
              {                                                                                                                                                        
                  _add.Ejecutar(dto);
                  return Ok();
              }
              catch (Exception ex)
              {
                  return BadRequest(ex.Message);
              }
          }                                                                                                                                                            
   
          [HttpPut("{id}")]                                                                                                                                            
          public IActionResult Update(int id, EditEquipmentDto dto)
          {
              try
              {
                  _update.Ejecutar(dto);
                  return Ok();
              }                                                                                                                                                        
              catch (Exception ex)
              {                                                                                                                                                        
                  return BadRequest(ex.Message);
              }
          }

          [HttpDelete("{id}")]
          public IActionResult Delete(int id)
          {
              try
              {
                  _delete.Ejecutar(id);
                  return Ok();
              }
              catch (Exception ex)
              {
                  return BadRequest(ex.Message);
              }
          }

    }
}
