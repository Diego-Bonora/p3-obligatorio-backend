namespace LogicaNegocio.Entidades;

public class Audit
{
    public Audit(VODate date, string action, string user)
    {
        Date = date;
        Action = action;
        User = user;
    }

    private Audit()
    {
    }

    public int Id { get; private set; }
    public VODate Date { get; private set; }
    public string Action { get; private set; }
    public string User { get; private set; }
}