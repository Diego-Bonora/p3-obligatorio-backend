namespace LogicaNegocio.Entidades;

public abstract class FrameType
{
    public FrameType()
    {
    }

    public FrameType(int id)
    {
        Id = id;
    }

    public int Id { get; private set; }
}