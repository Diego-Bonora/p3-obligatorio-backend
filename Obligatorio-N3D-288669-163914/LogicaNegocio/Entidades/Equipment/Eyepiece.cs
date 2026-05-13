using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Eyepiece : Equipment
{
    protected Eyepiece()
    {
    }

    public Eyepiece(int id, VOBrand brand, VOModel model, VOStock stock, VODiameter diameter,
        VOViewingAngle viewingAngle) : base(id, brand, model, stock)
    {
        Diameter = diameter;
        ViewingAngle = viewingAngle;
        Validate();
    }

    public VODiameter Diameter { get; private set; }

    public VOViewingAngle ViewingAngle { get; private set; }

    public void Validate()
    {
    }
}