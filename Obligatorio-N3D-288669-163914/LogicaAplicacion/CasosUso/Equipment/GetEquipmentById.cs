using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Mappers;
using LogicaNegocio.Excepciones;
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
        if (equipment == null)
            throw new EquipmentNotFoundException("No se encontró el equipo");
        return EquipmentMapper.ToEditDto(equipment);
    }
}
