namespace LogicaNegocio.Excepciones;

public class TypeInvalidException : LogicaNegocioException
{
    public TypeInvalidException() { }

    public TypeInvalidException(string? message) : base(message) { }
}