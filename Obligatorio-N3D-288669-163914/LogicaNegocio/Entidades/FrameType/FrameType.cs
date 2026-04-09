namespace LogicaNegocio.Entidades;

public abstract class FrameType
{
    public int Id { get; set; }

    public FrameType()
    {
        
    }

    public FrameType(int id)
    {
        Id = id;
    }
}