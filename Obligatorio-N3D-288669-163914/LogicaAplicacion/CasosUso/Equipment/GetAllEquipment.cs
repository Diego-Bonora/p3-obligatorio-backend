using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Equipment;

public class GetAllEquipment : ICUGetAll<ListEquipmentDto>
{
    private readonly IRepositorioEquipment _repo;

    public GetAllEquipment(IRepositorioEquipment repo)
    {
        _repo = repo;
    }

    public IEnumerable<ListEquipmentDto> Ejecutar()
    {
        return EquipmentMapper.ToListDto(_repo.GetAll());
    }
}