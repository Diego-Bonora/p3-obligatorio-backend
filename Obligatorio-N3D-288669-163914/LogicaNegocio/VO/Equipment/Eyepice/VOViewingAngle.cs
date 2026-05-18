namespace LogicaNegocio.Excepciones;

public record VOViewingAngle
{
    public double? Value { get; private set; }

    public VOViewingAngle(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new ViewingAngleInvalidException();
        }
    }
}