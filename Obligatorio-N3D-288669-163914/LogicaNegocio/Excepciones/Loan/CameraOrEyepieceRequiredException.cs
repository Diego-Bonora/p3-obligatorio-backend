namespace LogicaNegocio.Excepciones.Loan;

public class CameraOrEyepieceRequiredException : LogicaNegocioException
{
    public CameraOrEyepieceRequiredException() { }
    public CameraOrEyepieceRequiredException(string? message) : base(message) { }
}
