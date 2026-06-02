using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.Acceso_a_Datos.EF;

public class RepositorioCelestialObject : IRepositorioCelestialObject
{
    private readonly Context _context;

    public RepositorioCelestialObject(Context context)
    {
        _context = context;
    }

    public IEnumerable<CelestialObject> GetAll()
    {
        return _context.CelestialObjects.ToList();
    }

    public CelestialObject? GetById(int id)
    {
        return _context.CelestialObjects.FirstOrDefault(c => c.Id == id);
    }
}
