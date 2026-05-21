namespace LogicaNegocio.Excepciones;

public class DiameterInvalidException : LogicaNegocioException
{
    public DiameterInvalidException() { }
    
    public DiameterInvalidException(string? message) : base(message) { }
}