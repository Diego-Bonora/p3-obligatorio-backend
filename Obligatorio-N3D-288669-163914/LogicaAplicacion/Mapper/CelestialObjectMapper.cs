using LogicaAplicacion.Dtos.CelestialObject;
using LogicaNegocio.Entidades;

namespace LogicaAplicacion.Mappers;

public static class CelestialObjectMapper
{
    public static ListCelestialObjectDto ToDto(CelestialObject celestialObject)
    {
        return new ListCelestialObjectDto(
            celestialObject.Id,
            celestialObject.Name.Value,
            celestialObject.Type.Value);
    }

    public static IEnumerable<ListCelestialObjectDto> ToListDto(IEnumerable<CelestialObject> celestialObjects)
    {
        return celestialObjects.Select(ToDto);
    }
    public static ListCelestialObjectRankingDto ToRankingDto(IGrouping<int, Booking> group)                                                                                                                                          
    {                                                                                                                                                                                                                                
        return new ListCelestialObjectRankingDto(                                                                                                                                                                                    
            group.First().CelestialObject.Name.Value,                                                                                                                                                                                
            group.First().CelestialObject.Type.Value,                                                                                                                                                                                
            group.Count()                   
        );                                                                                                                                                                                                                           
    }  
}
