namespace LogicaNegocio.Excepciones;

public record VOPayload
{
    public double? Value { get; private set; }

    public VOPayload(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new PayloadInvalidException();
        }
    }
}