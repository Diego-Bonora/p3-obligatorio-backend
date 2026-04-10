namespace LogicaNegocio.Excepciones;

public record VOType
{
    public string Value { get; private set; }

    public VOType(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new TypeInvalidException();
        }
    }
}