namespace LogicaNegocio.Excepciones.Loan;

public class LoanAlreadyReturnedException : LogicaNegocioException
{
    public LoanAlreadyReturnedException(string message) : base(message) { }
}
