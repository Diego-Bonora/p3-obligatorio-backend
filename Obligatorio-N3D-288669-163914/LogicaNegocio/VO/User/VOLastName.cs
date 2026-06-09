namespace LogicaNegocio.Excepciones;

public record VOLastName
{
    public string Value { get; private set; }

    public VOLastName(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new LastNameInvalidException("El apellido no puede estar vacío.");    
        }
    }
}