namespace LogicaNegocio.Excepciones;

public class FocalDistanceInvalidException : LogicaNegocioException
{
    public FocalDistanceInvalidException()
    {
    }

    public FocalDistanceInvalidException(string? message) : base(message)
    {
    }
}