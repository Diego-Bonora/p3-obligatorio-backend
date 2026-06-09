using LogicaAplicacion.Dtos.User;
using LogicaAplicacion.Mappers;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.User;

public class GetAllMembers : ICUGetAll<ListMemberDto>
{
    private readonly IRepositorioUser _repo;

    public GetAllMembers(IRepositorioUser repo)
    {
        _repo = repo;
    }

    public IEnumerable<ListMemberDto> Ejecutar()
    {
        return _repo.GetAll()
            .OfType<Member>()
            .Select(UserMapper.ToMemberDto);
    }
}
