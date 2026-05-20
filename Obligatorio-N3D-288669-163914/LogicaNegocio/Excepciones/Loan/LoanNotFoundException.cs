namespace LogicaNegocio.Excepciones.Loan;

public class LoanNotFoundException : LogicaNegocioException
{
    public LoanNotFoundException(string message) : base(message) { }
}
