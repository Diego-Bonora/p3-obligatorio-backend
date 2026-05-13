using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public abstract class Equipment
{
    protected Equipment()
    {
    }

    public Equipment(int id, VOBrand brand, VOModel model, VOStock stock)
    {
        Id = id;
        Brand = brand;
        Model = model;
        Stock = stock;
        Validate();
    }

    public int Id { get; private set; }
    public VOBrand Brand { get; private set; }
    public VOModel Model { get; private set; }
    public VOStock Stock { get; private set; }

    public void Validate()
    {
    }
}