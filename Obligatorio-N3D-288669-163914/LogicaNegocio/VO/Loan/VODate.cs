namespace LogicaNegocio.Entidades;

public record VODate
{
    public DateTime Value { get; private set; }
    
    public VODate(DateTime value)
    {
        Value = value;
        Validate();
    }
    private void Validate()
    {
        
    }
}