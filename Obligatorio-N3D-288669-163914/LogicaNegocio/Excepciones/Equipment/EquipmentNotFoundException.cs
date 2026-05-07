namespace LogicaNegocio.Excepciones;

public class EquipmentNotFoundException : LogicaNegocioException
{
    public EquipmentNotFoundException()
    {
    }

    public EquipmentNotFoundException(string? message) : base(message)
    {
    }
}