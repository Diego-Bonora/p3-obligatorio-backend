namespace LogicaNegocio.Entidades;

public class Audit
{
    public Audit(VODate date, string action, string user, int entityId, string entityType)
    {
        Date = date;
        Action = action;
        User = user;
        EntityId = entityId;                                                                                                                                                                                                         
        EntityType = entityType;  
    }

    private Audit()
    {
    }

    public int Id { get; private set; }
    public VODate Date { get; private set; }
    public string Action { get; private set; }
    public string User { get; private set; }
    public int EntityId { get; private set; }   
    public string EntityType { get; private set; }

}