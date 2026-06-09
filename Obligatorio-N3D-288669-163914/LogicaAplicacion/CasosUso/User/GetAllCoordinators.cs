using LogicaAplicacion.Dtos.User;
using LogicaAplicacion.Mappers;
using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.User;

public class GetAllCoordinators : ICUGetAll<ListCoordinatorDto>
{
    private readonly IRepositorioUser _repo;

    public GetAllCoordinators(IRepositorioUser repo)
    {
        _repo = repo;
    }

    public IEnumerable<ListCoordinatorDto> Ejecutar()
    {
        return _repo.GetAll()
            .OfType<Coordinator>()
            .Select(UserMapper.ToCoordinatorDto);
    }
}