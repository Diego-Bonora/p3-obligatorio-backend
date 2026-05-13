namespace LogicaNegocio.Entidades;

public abstract class SensorType
{
    public SensorType()
    {
    }

    public SensorType(int id)
    {
        Id = id;
    }

    public int Id { get; private set; }
}