using LogicaAplicacion.Dtos.User;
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
            .Select(c => new ListCoordinatorDto(c.Id, c.Name.Value, c.LastName.Value));
    }
}