namespace LogicaAplicacion.Dtos.Audits;

public record ListAuditDto(
    int Id,
    DateTime Date,
    string Action,
    int UserId,
    string Username,
    int EntityId,
    string EntityType
);