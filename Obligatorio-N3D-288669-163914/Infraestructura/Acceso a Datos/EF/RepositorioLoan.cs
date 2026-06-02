using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;
using Microsoft.EntityFrameworkCore;

namespace Infraestructura.Acceso_a_Datos.EF;

public class RepositorioLoan : IRepositorioLoan
{
    private readonly Context _context;

    public RepositorioLoan(Context context)
    {
        _context = context;
    }

    public void Add(Loan obj)
    {
        _context.Loans.Add(obj);
        _context.SaveChanges();
    }

    public IEnumerable<Loan> GetAll()
    {
        return _context.Loans
            .Include(l => l.Member)
            .Include(l => l.Telescope)
            .Include(l => l.Mount).ThenInclude(m => m.FrameType)
            .Include(l => l.Camera).ThenInclude(c => c.SensorType)
            .Include(l => l.Eyepiece)
            .Include(l => l.Status)
            .ToList();
    }

    public Loan? GetById(int id)
    {
        return _context.Loans
            .Include(l => l.Member)
            .Include(l => l.Telescope)
            .Include(l => l.Mount).ThenInclude(m => m.FrameType)
            .Include(l => l.Camera).ThenInclude(c => c.SensorType)
            .Include(l => l.Eyepiece)
            .Include(l => l.Status)
            .FirstOrDefault(l => l.Id == id);
    }

    public void Update(Loan obj)
    {
        _context.Loans.Update(obj);
        _context.SaveChanges();
    }
}
