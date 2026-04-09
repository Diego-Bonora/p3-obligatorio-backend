using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Mount
{
    public VOFrameType FrameType { get; set; }

    public VOPayload Payload { get; set; }

    public bool Computerized { get; set; }

    private Mount()
    {
        
    }

    public Mount(VOFrameType frameType, VOPayload payload, bool computerized)
    {
        FrameType = frameType;
        Payload = payload;
        Computerized = computerized;
        Validate();
    }

    public void Validate()
    {
        
    }
}