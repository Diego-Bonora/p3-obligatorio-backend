namespace LogicaNegocio.Excepciones;

public record VOViewingAngle
{
    public VOViewingAngle(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new ViewingAngleInvalidException();
    }
}