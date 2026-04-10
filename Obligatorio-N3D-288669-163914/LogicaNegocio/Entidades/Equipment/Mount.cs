using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Mount:Equipment
{
    public FrameType FrameType { get; set; }
    public VOPayload Payload { get; set; }
    public bool Computerized { get; set; }

    private Mount()
    
    {
        
    }

    public Mount(FrameType frameType, VOPayload payload, bool computerized)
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