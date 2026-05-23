namespace LogicaNegocio.Excepciones;

public record VOOpening
{
    public VOOpening(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new OpeningInvalidException();
    }
}