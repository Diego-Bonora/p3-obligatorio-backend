namespace LogicaNegocio.Excepciones;

public class VOStock
{
    public int Value { get; private set; }

    public VOStock(int value)
    {
        Value = value;
        Validate();
    }

    public void Validate()
    {
        if (Value < 0)
        {
            throw new StockInvalidException();
        }
    }
}
