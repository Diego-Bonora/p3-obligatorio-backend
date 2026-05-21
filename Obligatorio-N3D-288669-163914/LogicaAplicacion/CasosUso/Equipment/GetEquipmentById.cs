using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Mappers;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Equipment;

public class GetEquipmentById : ICUGetById<EditEquipmentDto>
{
    private readonly IRepositorioEquipment _repo;

    public GetEquipmentById(IRepositorioEquipment repo)
    {
        _repo = repo;
    }

    public EditEquipmentDto Ejecutar(int id)
    {
        var equipment = _repo.GetById(id);
        return EquipmentMapper.ToEditDto(equipment);
    }
}