namespace LogicaNegocio.Excepciones;

public class LoanNotActiveForBookingException : LogicaNegocioException
{
    public LoanNotActiveForBookingException() { }
    public LoanNotActiveForBookingException(string? message) : base(message) { }
}
