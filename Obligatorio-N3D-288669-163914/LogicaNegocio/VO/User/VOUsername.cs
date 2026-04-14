namespace LogicaNegocio.Excepciones;

public record VOUsername
{
    public string Value { get; private set; }

    public VOUsername(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new UsernameInvalidException("El usuario no puede estar vacio");
        }
    }
}