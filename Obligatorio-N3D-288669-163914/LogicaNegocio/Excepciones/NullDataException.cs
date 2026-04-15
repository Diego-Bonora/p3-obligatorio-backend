namespace LogicaNegocio.Excepciones;

public class NullDataException:LogicaNegocioException
{
    public NullDataException() { }
    
    public NullDataException(string? message): base(message) { }
}