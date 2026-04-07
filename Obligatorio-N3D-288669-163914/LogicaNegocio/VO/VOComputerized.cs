namespace LogicaNegocio.Excepciones;

public record VOComputerized
{
    public bool Value { get; set; }

    public VOComputerized(bool value)
    {
        Value = value;
    }
}