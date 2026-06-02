using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Mappers;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class GetActiveLoansByMember : ICUGetAllById<ListActiveLoanDto>
{
    private readonly IRepositorioLoan _repoLoan;

    public GetActiveLoansByMember(IRepositorioLoan repoLoan)
    {
        _repoLoan = repoLoan;
    }

    public IEnumerable<ListActiveLoanDto> Ejecutar(int memberId)
    {
        var activeLoans = _repoLoan.GetAll()
            .Where(l => l.Member.Id == memberId && l.Status is OnLoan);
        return ActiveLoanMapper.ToListDto(activeLoans);
    }
}
