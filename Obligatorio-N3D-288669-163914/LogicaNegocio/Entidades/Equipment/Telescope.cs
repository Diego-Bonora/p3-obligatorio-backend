using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Telescope : Equipment
{
    private Telescope()
    {
    }

    public Telescope(int id, VOBrand brand, VOModel model, VOStock stock, VOOpening opening, VOFocalRatio focalRatio,
        VOFocalDistance focalDistance, VOWeight weight) : base(id, brand, model, stock)
    {
        Opening = opening;
        FocalRatio = focalRatio;
        FocalDistance = focalDistance;
        Weight = weight;
        Validate();
    }

    public VOOpening Opening { get; set; }

    public VOFocalRatio FocalRatio { get; set; }

    public VOFocalDistance FocalDistance { get; set; }

    public VOWeight Weight { get; set; }

    public void Validate()
    {
    }
}