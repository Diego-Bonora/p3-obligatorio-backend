using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public abstract class Equipment
{
    public int Id { get; set; }
    public VOBrand Brand { get; set; }
    public VOModel Model { get; set; }
    public VOStock Stock { get; set; }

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

    public void Validate()
    {
        
    }
    
}