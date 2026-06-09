namespace LogicaNegocio.Excepciones;

public record VOWeight
{
    public VOWeight(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new WeightInvalidException( "El peso debe ser mayor a 0.");
    }
}