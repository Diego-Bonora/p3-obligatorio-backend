namespace LogicaNegocio.Excepciones;

public class EquipmentTypeInvalidException : LogicaNegocioException
{
    public EquipmentTypeInvalidException()
    {
    }

    public EquipmentTypeInvalidException(string? message) : base(message)
    {
    }
}