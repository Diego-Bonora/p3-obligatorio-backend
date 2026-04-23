using LogicaAplicacion.Dtos.Equipment;
using LogicaNegocio.Entidades;

namespace LogicaAplicacion.Mappers;

public static class EquipmentMapper
{
    public static ListEquipmentDto ToDto(Equipment equipment)
    {
        return new ListEquipmentDto(
            equipment.Id,
            equipment.GetType().Name,
            equipment.Brand.Value,
            equipment.Model.Value,
            equipment.Stock.Value
        );
    }

    public static IEnumerable<ListEquipmentDto> ToListDto(IEnumerable<Equipment> equipments)
    {
        var lista = new List<ListEquipmentDto>();
        foreach (var item in equipments) lista.Add(ToDto(item));
        return lista;
    }
}