namespace LogicaNegocio.Excepciones;

public class SensorTypeInvalidException : LogicaNegocioException
{
    public SensorTypeInvalidException()
    {
    }

    public SensorTypeInvalidException(string? message) : base(message)
    {
    }
}