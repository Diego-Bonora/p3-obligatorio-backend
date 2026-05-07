namespace LogicaNegocio.Excepciones;

public class EquipmentAlreadyExistsException : LogicaNegocioException
{
    public EquipmentAlreadyExistsException()
    {
    }

    public EquipmentAlreadyExistsException(string? message) : base(message)
    {
    }
}