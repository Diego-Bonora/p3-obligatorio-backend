namespace LogicaNegocio.Excepciones;

public record VOPixelSize
{
    public double? Value { get; private set; }

    public VOPixelSize(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new PixelSizeInvalidException();
        }
    }
}