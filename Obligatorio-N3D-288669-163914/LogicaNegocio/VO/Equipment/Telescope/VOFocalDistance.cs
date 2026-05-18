namespace LogicaNegocio.Excepciones;

public record VOFocalDistance
{
    public double? Value { get; private set; }

    public VOFocalDistance(double? value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new FocalDistanceInvalidException();
        }
    }
    
}