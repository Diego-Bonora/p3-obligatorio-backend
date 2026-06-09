namespace LogicaNegocio.Excepciones;

public record VOFocalRatio
{
    public VOFocalRatio(string value)
    {
        Value = value;
        Validate();
    }

    public string Value { get; private set; }
    private void Validate()
    {                                                                                                                                                                                                                                
       
    }

}