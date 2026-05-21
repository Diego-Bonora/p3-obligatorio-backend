namespace LogicaNegocio.Excepciones;

public class PhoneInvalidException : LogicaNegocioException
{
    public PhoneInvalidException() { }
    
    public PhoneInvalidException(string? message) : base(message) { }
}