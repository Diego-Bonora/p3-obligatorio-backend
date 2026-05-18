namespace LogicaNegocio.Excepciones.Loan;

public class DateInvalidException : LogicaNegocioException
{
    public DateInvalidException() { }
    public DateInvalidException(string? message) : base(message) { }
}