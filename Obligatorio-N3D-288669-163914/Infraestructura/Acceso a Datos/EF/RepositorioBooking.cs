using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Acceso_a_Datos.EF;

public class RepositorioBooking : IRepositorioBooking
{
    private readonly Context _context;

    public RepositorioBooking(Context context)
    {
        _context = context;
    }

    public void Add(Booking obj)
    {
        _context.Bookings.Add(obj);
        _context.SaveChanges();
    }

    public IEnumerable<Booking> GetAll()
    {
        return _context.Bookings
            .Include(b => b.Loan).ThenInclude(l => l.Telescope)
            .Include(b => b.Loan).ThenInclude(l => l.Camera)
            .Include(b => b.Loan).ThenInclude(l => l.Eyepiece)
            .Include(b => b.CelestialObject)
            .ToList();
    }
    public IEnumerable<Booking> GetCelestialObjectRanking()                                                                                                                                                                          
    {                                                                                                                                                                                                                                
        return _context.Bookings
            .Include(b => b.CelestialObject)                                                                                                                                                                                        
            .ToList();
    }    
}
