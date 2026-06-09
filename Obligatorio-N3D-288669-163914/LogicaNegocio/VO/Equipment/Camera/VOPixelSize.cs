namespace LogicaNegocio.Excepciones;

public record VOPixelSize
{
    public VOPixelSize(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new PixelSizeInvalidException( "El tamaño del píxel debe ser mayor a 0.");
    }
}