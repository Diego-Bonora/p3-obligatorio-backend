namespace LogicaNegocio.Excepciones;

public record VOModel
{
    public string Value { get; private set; }

    public VOModel(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new ModelInvalidException();
        }
    }
}
