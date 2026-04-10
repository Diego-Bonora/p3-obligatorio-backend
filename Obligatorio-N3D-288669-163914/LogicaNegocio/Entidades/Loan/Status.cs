namespace LogicaNegocio.Entidades;

public abstract class Status
{
    public int Id { get; set; }
    protected Status(){ }
    
    public Status(int id)
    {
        Id = id;
        Validate();
    }
    public void Validate()
    {
        
    }
}