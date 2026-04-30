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

    public static EditEquipmentDto ToEditDto(Equipment equipment)
    {
        return equipment switch
        {
            Telescope t => new EditEquipmentDto(t.Id, "Telescope",
                t.Brand.Value, t.Model.Value, t.Stock.Value,
                t.Opening.Value, t.FocalRatio.Value, t.FocalDistance.Value, t.Weight.Value,
                null, null, null, null, null, null, null, null),

            Camera c => new EditEquipmentDto(c.Id, "Camera",
                c.Brand.Value, c.Model.Value, c.Stock.Value,
                null, null, null, null,
                c.SensorType.GetType().Name, c.Resolution.Value, c.PixelSize.Value,
                null, null, null, null, null),

            Mount m => new EditEquipmentDto(m.Id, "Mount",
                m.Brand.Value, m.Model.Value, m.Stock.Value,
                null, null, null, null, null, null, null,
                m.FrameType is Alt_azimuth ? "AltAzimuth" : m.FrameType.GetType().Name,
                m.Payload.Value, m.Computerized,
                null, null),

            Eyepiece e => new EditEquipmentDto(e.Id, "Eyepiece",
                e.Brand.Value, e.Model.Value, e.Stock.Value,
                null, null, null, null, null, null, null, null, null, null,
                e.Diameter.Value, e.ViewingAngle.Value),

            _ => throw new LogicaNegocio.Excepciones.EquipmentTypeInvalidException("Tipo de equipo inválido")
        };
    }
}
