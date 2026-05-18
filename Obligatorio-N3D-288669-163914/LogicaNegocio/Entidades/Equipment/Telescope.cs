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

    public VOOpening Opening { get; private set; }
    public VOFocalRatio FocalRatio { get; private set; }
    public VOFocalDistance FocalDistance { get; private set; }
    public VOWeight Weight { get; private set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(FocalRatio?.Value))
            throw new FocalRatioInvalidException("La relación focal no puede estar vacía.");
    }
}
