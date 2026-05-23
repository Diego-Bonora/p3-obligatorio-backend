namespace LogicaNegocio.Excepciones;

public class FocalRatioInvalidException : LogicaNegocioException
{
    public FocalRatioInvalidException() { }
    
    public FocalRatioInvalidException(string? message) : base(message) { }
}