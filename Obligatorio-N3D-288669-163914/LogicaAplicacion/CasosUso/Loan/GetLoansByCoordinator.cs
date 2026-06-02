using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class GetLoansByCoordinator : ICUGetAllById<ListLoanDto>
{                                                                                                                                                                                                                                
    private readonly IRepositorioLoan _repoLoan;
                                                                                                                                                                                                                                   
    public GetLoansByCoordinator(IRepositorioLoan repoLoan)
    {                                                                                                                                                                                                                            
        _repoLoan = repoLoan;               
    }                                   

    public IEnumerable<ListLoanDto> Ejecutar(int coordinatorId)                                                                                                                                                                  
    {                                   
        return LoanMapper.ToListDto(_repoLoan.GetByCoordinatorId(coordinatorId));                                                                                                                                                
    }                                                                                                                                                                                                                            
}
