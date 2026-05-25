namespace LogicaNegocio.Excepciones;

public class UnauthorizedException : LogicaNegocioException
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}