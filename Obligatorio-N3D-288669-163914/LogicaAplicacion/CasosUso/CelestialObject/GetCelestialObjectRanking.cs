using LogicaAplicacion.Dtos.CelestialObject;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.CelestialObject;

 public class GetCelestialObjectRanking : ICUGetAll<ListCelestialObjectRankingDto>                                                                                                                                                
  {                                                                                                                                                                                                                                
      private readonly IRepositorioBooking _repoBooking;
                                                                                                                                                                                                                                   
      public GetCelestialObjectRanking(IRepositorioBooking repoBooking)
      {
          _repoBooking = repoBooking;                                                                                                                                                                                              
      }
                                                                                                                                                                                                                                   
      public IEnumerable<ListCelestialObjectRankingDto> Ejecutar()
      {                                   
          return _repoBooking.GetCelestialObjectRanking()
              .GroupBy(b => b.CelestialObject.Id)                                                                                                                                                                                          
              .Select(CelestialObjectMapper.ToRankingDto)
              .OrderByDescending(dto => dto.TimesObserved);  
      }                                                                                                                                                                                                                            
  }    