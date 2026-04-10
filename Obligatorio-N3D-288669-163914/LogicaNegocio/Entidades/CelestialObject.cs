using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class CelestialObject
{
    public int Id { get; set; }
    public VOName Name { get; set; }
    public VOType Type { get; set; }
    public VOApparentMagnitude ApparentMagnitude { get; set; }

    private CelestialObject() { }

    public CelestialObject(int id, VOName name, VOType type, VOApparentMagnitude apparentMagnitude)
    {
        Id = id;
        Name = name;
        Type = type;
        ApparentMagnitude = apparentMagnitude;
        Validate();
    }

    public void Validate()
    {
        
    }
}