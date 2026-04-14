namespace LogicaNegocio.Excepciones;

public class UsernameInvalidException : LogicaNegocioException
{
    public UsernameInvalidException() { }
    
    public UsernameInvalidException(string? message):base(message) { }
}