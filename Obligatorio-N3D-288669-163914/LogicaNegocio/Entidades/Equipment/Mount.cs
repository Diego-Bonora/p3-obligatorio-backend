using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Mount : Equipment
{
    private Mount()

    {
    }

    public Mount(int id, VOBrand brand, VOModel model, VOStock stock, FrameType frameType, VOPayload payload,
        bool computerized) : base(id, brand, model, stock)
    {
        FrameType = frameType;
        Payload = payload;
        Computerized = computerized;
        Validate();
    }

    public FrameType FrameType { get; set; }
    public VOPayload Payload { get; set; }
    public bool Computerized { get; set; }

    public void Validate()
    {
    }
}