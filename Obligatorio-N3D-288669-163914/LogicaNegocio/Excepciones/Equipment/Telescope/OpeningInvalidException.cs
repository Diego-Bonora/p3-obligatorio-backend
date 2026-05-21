namespace LogicaNegocio.Excepciones;

public class OpeningInvalidException : LogicaNegocioException
{
    public OpeningInvalidException() { }
    
    public OpeningInvalidException(string? message) : base(message) { }
}