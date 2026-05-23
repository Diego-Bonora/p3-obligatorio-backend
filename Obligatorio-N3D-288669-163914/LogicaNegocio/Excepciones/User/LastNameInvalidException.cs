namespace LogicaNegocio.Excepciones;

public class LastNameInvalidException : LogicaNegocioException
{
    public LastNameInvalidException() { }
    
    public LastNameInvalidException(string? message) : base(message) { }
}