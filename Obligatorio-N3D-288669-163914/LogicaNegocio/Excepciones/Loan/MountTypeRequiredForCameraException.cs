namespace LogicaNegocio.Excepciones.Loan;

public class MountTypeRequiredForCameraException : LogicaNegocioException
{
    public MountTypeRequiredForCameraException() { }
    public MountTypeRequiredForCameraException(string? message) : base(message) { }
}
