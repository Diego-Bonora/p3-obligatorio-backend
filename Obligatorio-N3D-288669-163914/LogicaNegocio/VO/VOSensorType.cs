namespace LogicaNegocio.Excepciones;

public record VOSensorType
{
    public string Value { get; private set; }

    public VOSensorType(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new SensorTypeInvalidException();
        }
    }
}