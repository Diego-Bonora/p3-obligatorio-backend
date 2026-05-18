using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Mount : Equipment
{
    private Mount()

    {
    }

    public Mount(int id, VOBrand brand, VOModel model, VOStock stock, FrameType frameType, VOPayload payload,
        bool?computerized) : base(id, brand, model, stock)
    {
        FrameType = frameType;
        Payload = payload;
        Computerized = computerized;
        Validate();
    }

    public FrameType FrameType { get; private set; }
    public VOPayload Payload { get; private set; }
    public bool? Computerized { get; private set; }

    public void Validate()
    {
    }
}