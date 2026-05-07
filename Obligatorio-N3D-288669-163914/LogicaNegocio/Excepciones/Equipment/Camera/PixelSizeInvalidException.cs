namespace LogicaNegocio.Excepciones;

public class PixelSizeInvalidException : LogicaNegocioException
{
    public PixelSizeInvalidException()
    {
    }

    public PixelSizeInvalidException(string? message) : base(message)
    {
    }
}