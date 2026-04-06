namespace LogicaNegocio.Excepciones;

public record VOBrand
{
    public string Value { get; private set; }

    public VOBrand(string value)
    {
        Value = value;
        Validate();
    }

    public void Validate()
    {
        if (string.IsNullOrEmpty(Value.Trim()))
        {
            throw new BrandInvalidException();
        }
    }

}