using LogicaAplicacion.Dtos.Audits;
using LogicaAplicacion.Mapper;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Audits;

public class GetAllAudits : ICUGetAll<ListAuditDto>
{
    private readonly IRepositorioAudit _repoAudit;

    public GetAllAudits(IRepositorioAudit repoAudit)
    {
        _repoAudit = repoAudit;
    }

    public IEnumerable<ListAuditDto> Ejecutar()
    {
        return AuditMapper.ToListDto(_repoAudit.GetAll());
    }
}