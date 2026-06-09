namespace LogicaNegocio.Excepciones;

public record VOResolution
{
    public VOResolution(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new ResolutionInvalidException("La resolución debe ser mayor a 0.");
    }
}