namespace LogicaNegocio.Excepciones;

public record VOResolution
{
    public double? Value { get; private set; }

    public VOResolution(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new ResolutionInvalidException();
        }
    }
}