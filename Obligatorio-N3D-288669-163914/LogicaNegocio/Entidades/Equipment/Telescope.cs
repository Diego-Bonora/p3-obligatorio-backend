using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Telescope:Equipment
{
    public VOOpening Opening { get; set; }

    public VOFocalRatio FocalRatio { get; set; }

    public VOFocalDistance FocalDistance { get; set; }

    public VOWeight Weight { get; set; }

    private Telescope()
    {
        
    }

    public Telescope(VOOpening opening, VOFocalRatio focalRatio, VOFocalDistance focalDistance, VOWeight weight)
    {
        Opening = opening;
        FocalRatio = focalRatio;
        FocalDistance = focalDistance;
        Weight = weight;
        Validate();
    }

    public void Validate()
    {
        
    }
}