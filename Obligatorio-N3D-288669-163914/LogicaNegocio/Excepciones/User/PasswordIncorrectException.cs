namespace LogicaNegocio.Excepciones;

public class PasswordIncorrectException: LogicaNegocioException
{
    public PasswordIncorrectException() { }
    
    public PasswordIncorrectException(string? message): base(message) { }
}