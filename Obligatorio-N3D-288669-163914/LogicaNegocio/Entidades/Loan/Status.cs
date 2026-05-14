namespace LogicaNegocio.Entidades;

public abstract class Status
{
    protected Status()
    {
    }

    public Status(int id)
    {
        Id = id;
        Validate();
    }

    public int Id { get; private set; }

    public void Validate()
    {
    }
}