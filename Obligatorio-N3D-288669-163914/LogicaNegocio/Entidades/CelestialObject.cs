using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class CelestialObject
{
    private CelestialObject()
    {
    }

    public CelestialObject(int id, VOName name, VOType type, VOApparentMagnitude apparentMagnitude)
    {
        Id = id;
        Name = name;
        Type = type;
        ApparentMagnitude = apparentMagnitude;
        Validate();
    }

    public int Id { get; private set; }
    public VOName Name { get; private set; }
    public VOType Type { get; private set; }
    public VOApparentMagnitude ApparentMagnitude { get; set; }

    public void Validate()
    {
    }
}