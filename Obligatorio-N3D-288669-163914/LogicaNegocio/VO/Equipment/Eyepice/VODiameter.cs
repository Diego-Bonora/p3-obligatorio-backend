namespace LogicaNegocio.Excepciones;

public record VODiameter
{
    public double? Value { get; private set; }

    public VODiameter(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new DiameterInvalidException();
        }
    }
}