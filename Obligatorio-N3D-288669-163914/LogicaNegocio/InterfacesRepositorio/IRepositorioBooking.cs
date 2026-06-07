using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioBooking :
    IRepositorioAdd<Booking>,
    IRepositorioGetAll<Booking>
{
    IEnumerable<Booking> GetCelestialObjectRanking();

}
