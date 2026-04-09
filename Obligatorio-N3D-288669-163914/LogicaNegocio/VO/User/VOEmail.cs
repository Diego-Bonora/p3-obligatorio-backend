namespace LogicaNegocio.Excepciones;

public record VOEmail
{
    public string Value { get; private set; }

    public VOEmail(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new EmailInvalidException();
        }
    }
}