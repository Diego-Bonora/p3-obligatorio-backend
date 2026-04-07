namespace LogicaNegocio.Excepciones;

public record VOFrameType
{
    public string Value { get; private set; }

    public VOFrameType(string value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new FrameTypeInvalidException();
        }
    }
}