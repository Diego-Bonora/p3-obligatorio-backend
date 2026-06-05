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
     public IEnumerable<Loan> GetByCoordinatorId(int coordinatorId)                                                                                                                                                                   
  {                                                                                                                                                                                                                                
      var loanIds = _context.Audits                                                                                                                                                                                                
          .Where(a => a.UserId == coordinatorId && a.Action == "Alta de préstamo")                                                                                                                                                 
          .Select(a => a.EntityId)                                                                                                                                                                                                 
          .Distinct()                                                                                                                                                                                                              
          .ToList();                                                                                                                                                                                                               
                                                                                                                                                                                                                                   
      return _context.Loans
          .Include(l => l.Member)                                                                                                                                                                                                  
          .Include(l => l.Telescope)
          .Include(l => l.Mount).ThenInclude(m => m.FrameType)                                                                                                                                                                     
          .Include(l => l.Camera)             
          .Include(l => l.Eyepiece)           
          .Include(l => l.Status)         
          .Where(l => loanIds.Contains(l.Id))                                                                                                                                                                                      
          .ToList();                                                                                                                                                                                                               
  }  
     
  public IEnumerable<Loan> GetByMemberAndDate(int memberId, int month, int year)                                                                                                                                                   
  {               
      return _context.Loans
          .Include(l => l.Member)
          .Include(l => l.Telescope)                                                                                                                                                                                               
          .Include(l => l.Mount).ThenInclude(m => m.FrameType)
          .Include(l => l.Camera).ThenInclude(c => c.SensorType)                                                                                                                                                                   
          .Include(l => l.Eyepiece)
          .Include(l => l.Status)                                                                                                                                                                                                  
          .Where(l => l.Member.Id == memberId                                                                                                                                                                                      
                      && l.StartDate.Value.Month == month
                      && l.StartDate.Value.Year == year)                                                                                                                                                                              
          .ToList();                                                                                                                                                                                                               
  }
  public IEnumerable<Member> GetMembersByTelescope(int telescopeId)                                                                                                    
  {                                                                                                                                                                    
      return _context.Loans                                                                                                                                            
          .Include(l => l.Member)                                                                                                                                      
          .Include(l => l.Telescope)                                                                                                                                   
          .Where(l => l.Telescope.Id == telescopeId)                                                                                                                   
          .Select(l => l.Member)                                                                                                                                       
          .Distinct()                         
          .OrderByDescending(m => m.Name.Value)
          .ToList();
  } 
}
