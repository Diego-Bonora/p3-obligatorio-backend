namespace LogicaNegocio.Entidades;

public class Audit
{
    public Audit(VODate date, string action, int userId, int entityId, string entityType)
    {
        Date = date;
        Action = action;
        UserId = userId;
        EntityId = entityId;
        EntityType = entityType;
    }

    private Audit()
    {
    }

    public int Id { get; private set; }
    public VODate Date { get; private set; }
    public string Action { get; private set; }

    public User User { get; private set; }
    public int UserId { get; private set; }


    public int EntityId { get; private set; }
    public string EntityType { get; private set; }
}