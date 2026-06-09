namespace LogicaNegocio.Excepciones;

public record VOPayload
{
    public VOPayload(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new PayloadInvalidException("La carga útil debe ser mayor a 0.");
    }
}