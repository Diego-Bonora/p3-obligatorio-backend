namespace LogicaNegocio.Excepciones;

public class PayloadInvalidException : LogicaNegocioException
{
    public PayloadInvalidException()
    {
    }

    public PayloadInvalidException(string? message) : base(message)
    {
    }
}