namespace LogicaNegocio.Excepciones;

public record VOWeight
{
    public double? Value { get; private set; }

    public VOWeight(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new WeightInvalidException();
        }
    }
}