namespace LogicaNegocio.Excepciones;

public record VOStock
{
    public int Value { get; private set; }

    public VOStock(int value)
    {
        Value = value;
        Validate();
    }

    private void Validate()
    {
        if (Value < 0)
        {
            throw new StockInvalidException();
        }
    }
}
