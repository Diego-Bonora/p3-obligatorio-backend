namespace LogicaNegocio.Excepciones;

public record VOName
{
    public string Value { get; private set; }

    public VOName(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new NameInvalidException("El nombre no puede estar vacío.");  
        }
    }
}