namespace LogicaNegocio.Excepciones;

public class ApparentMagnitudeInvalidException : LogicaNegocioException
{
    public ApparentMagnitudeInvalidException() { }

    public ApparentMagnitudeInvalidException(string? message) : base(message) { }
}