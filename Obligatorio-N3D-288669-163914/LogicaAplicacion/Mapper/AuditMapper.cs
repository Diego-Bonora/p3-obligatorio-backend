using LogicaAplicacion.Dtos.Audits;
using LogicaNegocio.Entidades;

namespace LogicaAplicacion.Mapper;

public static class AuditMapper
{
    public static IEnumerable<ListAuditDto> ToListDto(IEnumerable<Audit> audits)
    {
        return audits.Select(a => new ListAuditDto(
            a.Id,                                   
            a.Date.Value,                       
            a.Action,    
            a.User,                                                                                                                                                                                                                      
            a.EntityId,
            a.EntityType 
        ));
    }
}