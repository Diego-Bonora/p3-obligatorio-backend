namespace LogicaNegocio.Excepciones;

public class WeightInvalidException : LogicaNegocioException
{
    public WeightInvalidException() { }
    
    public WeightInvalidException(string? message) : base(message) { }
}