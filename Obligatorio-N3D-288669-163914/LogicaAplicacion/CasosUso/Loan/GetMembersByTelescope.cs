using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class GetMembersByTelescope : ICUGetAllById<ListMemberByTelescopeDto>                                                                                         
{                                                                                                                                                                    
    private readonly IRepositorioLoan _repoLoan;                                                                                                                     
                                                                                                                                                                       
    public GetMembersByTelescope(IRepositorioLoan repoLoan)
    {                                                                                                                                                                
        _repoLoan = repoLoan;                                                                                                                                        
    }                                       
                                                                                                                                                                       
    public IEnumerable<ListMemberByTelescopeDto> Ejecutar(int telescopeId)
    {                                                                                                                                                                
        var members = _repoLoan.GetMembersByTelescope(telescopeId);
        return LoanMapper.ListMemberByTelescopeDto(members);                                                                                                       
    }                                       
}      