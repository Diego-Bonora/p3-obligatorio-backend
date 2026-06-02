using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class GetLoanById : ICUGetById<ListLoanDto>                                                                                                                                                                             
{                                                                                                                                                                                                                                
    private readonly IRepositorioLoan _repoLoan;                                                                                                                                                                               
                                                                                                                                                                                                                                   
    public GetLoanById(IRepositorioLoan repoLoan)
    {                                                                                                                                                                                                                            
        _repoLoan = repoLoan;                                                                                                                                                                                                  
    }                                   

    public ListLoanDto Ejecutar(int id)                                                                                                                                                                                          
    {
        return LoanMapper.ToDto(_repoLoan.GetById(id));                                                                                                                                                                          
    }   
}