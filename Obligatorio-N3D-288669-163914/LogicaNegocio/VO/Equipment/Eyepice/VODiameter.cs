namespace LogicaNegocio.Excepciones;

public record VODiameter
{
    public VODiameter(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new DiameterInvalidException("El diámetro debe ser mayor a 0.");
    }
}