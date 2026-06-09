namespace LogicaNegocio.Excepciones;

public record VOFocalDistance
{
    public VOFocalDistance(double value)
    {
        Value = value;
        Validate();
    }

    public double Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new FocalDistanceInvalidException("La distancia focal debe ser mayor a 0.");
    }
}