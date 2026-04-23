namespace LogicaNegocio.Excepciones;

public class ResolutionInvalidException : LogicaNegocioException
{
    public ResolutionInvalidException()
    {
    }

    public ResolutionInvalidException(string? message) : base(message)
    {
    }
}