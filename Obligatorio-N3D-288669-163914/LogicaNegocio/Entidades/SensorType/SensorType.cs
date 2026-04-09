namespace LogicaNegocio.Entidades;

public abstract class SensorType
{
    public int Id { get; set; }

    public SensorType()
    {
        
    }

    public SensorType(int id)
    {
        Id = id;
    }
}