namespace LogicaNegocio.Entidades.Audit;

public class Audit
{
    public Audit(int id, VODate date, string action, string type, string user)
    {
        Id = id;
        Date = date;
        Action = action;
        Type = Type;
        User = user;
    }

    private Audit()
    {
    }

    public int Id { get; private set; }
    public VODate Date { get; private set; }
    public string Action { get; private set; }
    public string Type { get; }
    public string User { get; private set; }
}