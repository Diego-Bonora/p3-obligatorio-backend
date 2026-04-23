using LogicaAplicacion.Dtos.Equipment;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Equipment;

public class AddEquipment : ICUAdd<AddEquipmentDto>
{
    private readonly IRepositorioEquipment _repo;

    public AddEquipment(IRepositorioEquipment repo)
    {
        _repo = repo;
    }

    public void Ejecutar(AddEquipmentDto dto)
    {
        if (dto == null) throw new NullDataException("El Equipo no puede ser nulo");

        var existe = _repo.GetByBrandAndModel(dto.Brand, dto.Model);
        if (existe != null)
            throw new EquipmentAlreadyExistsException("Ya existe un equipo con esa marca y modelo");

        LogicaNegocio.Entidades.Equipment equipment = dto.Type switch
        {
            "Telescope" => new Telescope(
                0,
                new VOBrand(dto.Brand),
                new VOModel(dto.Model),
                new VOStock(dto.Stock),
                new VOOpening(dto.Opening!.Value),
                new VOFocalRatio(dto.FocalRatio!),
                new VOFocalDistance(dto.FocalDistance!.Value),
                new VOWeight(dto.Weight!.Value)),

            "Camera" => new Camera(
                0,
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
                0,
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
                0,
                new VOBrand(dto.Brand),
                new VOModel(dto.Model),
                new VOStock(dto.Stock),
                new VODiameter(dto.Diameter!.Value),
                new VOViewingAngle(dto.ViewingAngle!.Value)),

            _ => throw new EquipmentTypeInvalidException("Tipo de equipo inválido")
        };
        _repo.Add(equipment);
    }
}