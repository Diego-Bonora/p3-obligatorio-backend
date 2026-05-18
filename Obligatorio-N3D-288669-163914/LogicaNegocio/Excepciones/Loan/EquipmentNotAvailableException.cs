namespace LogicaNegocio.Excepciones.Loan;

public class EquipmentNotAvailableException : LogicaNegocioException
{
    public EquipmentNotAvailableException() { }
    public EquipmentNotAvailableException(string? message) : base(message) { }
}
