namespace LogicaNegocio.Excepciones;

public record VOPassword
{
    public string Value { get; private set; }

    public VOPassword(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new PasswordInvalidException();
        }
    }
}