using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioAudit : IRepositorioAdd<Audit>, IRepositorioGetAll<Audit>
{
    IEnumerable<Audit> GetByLoanId(int loanId);
}