using LogicaAplicacion.Dtos.Equipment;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Equipment;

public class EditEquipment : ICUUpdate<EditEquipmentDto>
{
    private readonly IRepositorioEquipment _repo;

    public EditEquipment(IRepositorioEquipment repo)
    {
        _repo = repo;
    }

    public void Ejecutar(EditEquipmentDto dto)
    {
        if (dto == null) throw new NullDataException("El Equipo no puede ser nulo");

        var existente = _repo.GetById(dto.Id);
        if (existente == null)
            throw new EquipmentNotFoundException("No se encontró el equipo a editar");

        var duplicado = _repo.GetByBrandAndModel(dto.Brand, dto.Model);
        if (duplicado != null && duplicado.Id != dto.Id)
            throw new EquipmentAlreadyExistsException("Ya existe un equipo con esa marca y modelo");

        LogicaNegocio.Entidades.Equipment equipment = dto.Type switch
        {
            "Telescope" => new Telescope(
                dto.Id,
                new VOBrand(dto.Brand),
                new VOModel(dto.Model),
                new VOStock(dto.Stock),
                new VOOpening(dto.Opening!.Value),
                new VOFocalRatio(dto.FocalRatio!),
                new VOFocalDistance(dto.FocalDistance!.Value),
                new VOWeight(dto.Weight!.Value)),

            "Camera" => new Camera(
                dto.Id,
                new VOBrand(dto.Brand),
                new VOModel(dto.Model),
                new VOStock(dto.Stock),
                dto.SensorType switch
                {
                    "CMOS" => new CMOS(),
                    "CCD" => new CCD(),
                    _ => throw new SensorTypeInvalidException("Tipo de sensor inválido")
                },
                new VOResolution(dto.Resolution!.Value),
                new VOPixelSize(dto.PixelSize!.Value)),

            "Mount" => new Mount(
                dto.Id,
                new VOBrand(dto.Brand),
                new VOModel(dto.Model),
                new VOStock(dto.Stock),
                dto.FrameType switch
                {
                    "Equatorial" => new Equatorial(),
                    "AltAzimuth" => new Alt_azimuth(),
                    "Hybrid" => new Hybrid(),
                    _ => throw new FrameTypeInvalidException("Tipo de montura inválido")
                },
                new VOPayload(dto.Payload!.Value),
                dto.Computerized!.Value),

            "Eyepiece" => new Eyepiece(
                dto.Id,
                new VOBrand(dto.Brand),
                new VOModel(dto.Model),
                new VOStock(dto.Stock),
                new VODiameter(dto.Diameter!.Value),
                new VOViewingAngle(dto.ViewingAngle!.Value)),

            _ => throw new EquipmentTypeInvalidException("Tipo de equipo inválido")
        };
        _repo.Update(equipment);
    }
}
