using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioLoan :
    IRepositorioAdd<Loan>,
    IRepositorioGetAll<Loan>,
    IRepositorioGetById<Loan>,
    IRepositorioUpdate<Loan>
{
    IEnumerable<Loan> GetByCoordinatorId(int coordinatorId);
    IEnumerable<Loan> GetByMemberAndDate(int memberId, int month, int year);
    IEnumerable<Member> GetMembersByTelescope(int telescopeId);

}
