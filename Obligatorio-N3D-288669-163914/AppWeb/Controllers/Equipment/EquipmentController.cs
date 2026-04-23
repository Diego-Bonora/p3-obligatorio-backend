using AppWeb.Filters;
using AppWeb.Models.Equipment;
using LogicaAplicacion.Dtos.Equipment;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb.Controllers.Equipment;

public class EquipmentController : Controller
{
    private readonly ICUAdd<AddEquipmentDto> _add;
    private readonly ICUGetAll<ListEquipmentDto> _getAll;

    public EquipmentController(
        ICUAdd<AddEquipmentDto> add,
        ICUGetAll<ListEquipmentDto> getAll
    )
    {
        _add = add;
        _getAll = getAll;
    }

    [Loged]
    [Admin]
    public IActionResult Index()
    {
        var equipos = _getAll.Ejecutar();
        return View(equipos);
    }

    [Loged]
    [Admin]
    public IActionResult Add()
    {
        ViewBag.Types = new List<string> { "Telescope", "Camera", "Mount", "Eyepiece" };
        ViewBag.SensorTypes = new List<string> { "CMOS", "CCD" };
        ViewBag.FrameTypes = new List<string> { "Equatorial", "AltAzimuth", "Hybrid" };
        return View();
    }

    [HttpPost]
    public IActionResult Add(VMEquipment vm)
    {
        try
        {
            var dto = new AddEquipmentDto(0, vm.Type, vm.Brand, vm.Model, vm.Stock,
                vm.Opening, vm.FocalRatio, vm.FocalDistance, vm.Weight,
                vm.SensorType, vm.Resolution, vm.PixelSize,
                vm.FrameType, vm.Payload, vm.Computerized,
                vm.Diameter, vm.ViewingAngle);
            _add.Ejecutar(dto);
            return RedirectToAction("Index", "Equipment");
        }
        catch (Exception ex)
        {
            ViewBag.Types = new List<string> { "Telescope", "Camera", "Mount", "Eyepiece" };
            ViewBag.SensorTypes = new List<string> { "CMOS", "CCD" };
            ViewBag.FrameTypes = new List<string> { "Equatorial", "AltAzimuth", "Hybrid" };
            ViewBag.Error = ex.Message;
            return View(vm);
        }
    }
}