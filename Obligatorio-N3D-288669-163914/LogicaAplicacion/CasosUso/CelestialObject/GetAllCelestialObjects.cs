using LogicaAplicacion.Dtos.CelestialObject;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.CelestialObject;

public class GetAllCelestialObjects : ICUGetAll<ListCelestialObjectDto>
{
    private readonly IRepositorioCelestialObject _repo;

    public GetAllCelestialObjects(IRepositorioCelestialObject repo)
    {
        _repo = repo;
    }

    public IEnumerable<ListCelestialObjectDto> Ejecutar()
    {
        return CelestialObjectMapper.ToListDto(_repo.GetAll());
    }
}
