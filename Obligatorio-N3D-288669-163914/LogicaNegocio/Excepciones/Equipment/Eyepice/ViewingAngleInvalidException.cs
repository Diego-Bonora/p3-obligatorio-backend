namespace LogicaNegocio.Excepciones;

public class ViewingAngleInvalidException : LogicaNegocioException
{
    public ViewingAngleInvalidException() {}
    
    public ViewingAngleInvalidException(string? message) : base(message) { }
}