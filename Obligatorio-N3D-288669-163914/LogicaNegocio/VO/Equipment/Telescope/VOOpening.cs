namespace LogicaNegocio.Excepciones;

public record VOOpening
{
    public double? Value { get; private set; }

    public VOOpening(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new OpeningInvalidException();
        }
    }
}