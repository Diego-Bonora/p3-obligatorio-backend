namespace LogicaNegocio.Excepciones;

public record VOFocalRatio
{
    public string? Value { get; private set; }

    public VOFocalRatio(string? value)
    {
        Value = value;
    }
}