namespace LogicaNegocio.Excepciones;

public record VOApparentMagnitude
{
    public double Value { get; private set; }

    public VOApparentMagnitude(double value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new ApparentMagnitudeInvalidException();
        }
    }
}