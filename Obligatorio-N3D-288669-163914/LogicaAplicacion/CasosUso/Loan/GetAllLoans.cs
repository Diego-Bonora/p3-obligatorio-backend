using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class GetAllLoans : ICUGetAll<ListLoanDto>
{
    private readonly IRepositorioLoan _repoLoan;

    public GetAllLoans(IRepositorioLoan repoLoan)
    {
        _repoLoan = repoLoan;
    }

    public IEnumerable<ListLoanDto> Ejecutar()
    {
        return LoanMapper.ToListDto(_repoLoan.GetAll());
    }
}
