namespace LogicaNegocio.Entidades.Audit;

public class Audit
{
    public int Id { get; set; }
    public VODate Date { get; set; }
    public String Action { get; set; }
    public String Type { get; set; }
    public String User { get; set; }

    public Audit(int id, VODate date, String action,  String type,   String user)
    {
        Id = id;
        Date = date;
        Action = action;
        Type = Type;
        User = user;
        
        
    }

    private Audit(){ }
}