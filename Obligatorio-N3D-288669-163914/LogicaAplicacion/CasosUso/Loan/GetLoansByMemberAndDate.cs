using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class GetLoansByMemberAndDate : ICUGetAllByFilter<LoanByDateFilterDto, ListLoanByMemberDto>                                                                                                                               
{
    private readonly IRepositorioLoan _repoLoan;                                                                                                                                                                                 
                                                                                                                                                                                                                                   
    public GetLoansByMemberAndDate(IRepositorioLoan repoLoan)
    {                                                                                                                                                                                                                            
        _repoLoan = repoLoan;
    }

    public IEnumerable<ListLoanByMemberDto> Ejecutar(LoanByDateFilterDto filter)                                                                                                                                                 
    {
        var loans = _repoLoan.GetByMemberAndDate(filter.MemberId, filter.Month, filter.Year);                                                                                                                                    
        return LoanMapper.ToListByMemberDto(loans);
    }                                                                                                                                                                                                                            
}
