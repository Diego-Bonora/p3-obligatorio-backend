namespace LogicaNegocio.Excepciones.Loan;

public class MountIncompatibleException : LogicaNegocioException
{
    public MountIncompatibleException() { }
    public MountIncompatibleException(string? message) : base(message) { }
}
