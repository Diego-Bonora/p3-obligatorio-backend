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
        if (Math.Round(Value, 2) != Value)
            throw new ApparentMagnitudeInvalidException("La magnitud aparente debe tener como máximo 2 decimales.");
    }
}