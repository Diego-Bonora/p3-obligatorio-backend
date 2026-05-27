namespace LogicaAplicacion.Dtos.Audits;

public record ListAuditDto(
    int Id,                                                                                                                                                                                                                      
    DateTime Date,                                                                                                                                                                                                               
    string Action,                                                                                                                                                                                                               
    string User,                                                                                                                                                                                                                 
    int EntityId,                                                                                                                                                                                                                
    string EntityType  
);