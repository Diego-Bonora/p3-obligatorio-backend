namespace LogicaNegocio.Excepciones;

public record VOStock
{
    public VOStock(int value)
    {
        Value = value;
        Validate();
    }

    public int Value { get; }

    private void Validate()
    {
        if (Value < 0) throw new StockInvalidException("El stock no puede ser negativo");
    }
}