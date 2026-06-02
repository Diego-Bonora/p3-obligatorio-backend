using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioCelestialObject :
    IRepositorioGetAll<CelestialObject>,
    IRepositorioGetById<CelestialObject>
{
}
