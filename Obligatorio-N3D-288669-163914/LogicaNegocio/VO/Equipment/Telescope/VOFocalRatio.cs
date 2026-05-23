namespace LogicaNegocio.Excepciones;

public record VOFocalRatio
{
    public VOFocalRatio(string value)
    {
        Value = value;
    }

    public string Value { get; private set; }
}