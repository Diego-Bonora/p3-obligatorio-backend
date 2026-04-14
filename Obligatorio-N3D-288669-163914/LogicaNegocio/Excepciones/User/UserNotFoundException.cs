namespace LogicaNegocio.Excepciones;

public class UserNotFoundException: LogicaNegocioException
{
    public UserNotFoundException() { }
    
    public UserNotFoundException(string? message):base(message) { }
}