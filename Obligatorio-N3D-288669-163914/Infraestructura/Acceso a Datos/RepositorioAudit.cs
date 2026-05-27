using Infraestructura.Acceso_a_Datos.EF;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.Acceso_a_Datos;

public class RepositorioAudit : IRepositorioAudit
{
    private readonly Context _context;

    public RepositorioAudit(Context context)
    {
        _context = context;
    }

    public void Add(Audit audit)
    {
        _context.Audits.Add(audit);
        _context.SaveChanges();
    }

    public IEnumerable<Audit> GetAll()
    {
        return _context.Audits.ToList();
    }

    public IEnumerable<Audit> GetByLoanId(int loanId)
    {
        return _context.Audits.Where(a => a.EntityId == loanId && a.EntityType == "Loan").ToList();

    }
}