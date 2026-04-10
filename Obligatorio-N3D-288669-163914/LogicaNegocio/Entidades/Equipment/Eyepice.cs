using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Eyepice: Equipment
{
    public VODiameter Diameter { get; set; }

    public VOViewingAngle ViewingAngle { get; set; }

    protected Eyepice()
    {
        
    }

    public Eyepice(VODiameter diameter, VOViewingAngle viewingAngle)
    {
        Diameter = diameter;
        ViewingAngle = viewingAngle;
        Validate();
    }

    public void Validate()
    {
        
    }
}