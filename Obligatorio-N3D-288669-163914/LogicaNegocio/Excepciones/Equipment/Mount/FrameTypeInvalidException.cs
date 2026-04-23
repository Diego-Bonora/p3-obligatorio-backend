namespace LogicaNegocio.Excepciones;

public class FrameTypeInvalidException : LogicaNegocioException
{
    public FrameTypeInvalidException()
    {
    }

    public FrameTypeInvalidException(string? message) : base(message)
    {
    }
}