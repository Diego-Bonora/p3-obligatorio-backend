namespace LogicaNegocio.Excepciones;

public class RolInvalidException : LogicaNegocioException
{
    public RolInvalidException()
    {
    }

    public RolInvalidException(string message) : base(message)
    {
    }
}