namespace LogicaNegocio.Excepciones;

public record VOPhone
{
    public string Value { get; private set; }

    public VOPhone(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new PhoneInvalidException();
        }
    }
}