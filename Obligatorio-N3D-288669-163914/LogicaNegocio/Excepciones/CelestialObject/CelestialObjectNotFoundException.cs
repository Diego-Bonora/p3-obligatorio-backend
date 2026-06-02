namespace LogicaNegocio.Excepciones;

public class CelestialObjectNotFoundException : LogicaNegocioException
{
    public CelestialObjectNotFoundException() { }
    public CelestialObjectNotFoundException(string? message) : base(message) { }
}
