using LogicaAplicacion.Dtos.Audits;
using LogicaAplicacion.Mapper;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Audits;

public class GetAuditsByLoan : ICUGetAllById<ListAuditDto>
{
    private readonly IRepositorioAudit _repoAudit;

    public GetAuditsByLoan(IRepositorioAudit repoAudit)
    {
        _repoAudit = repoAudit;
    }

    public IEnumerable<ListAuditDto> Ejecutar(int loanId)
    {
        return AuditMapper.ToListDto(_repoAudit.GetByLoanId(loanId));
    }
}