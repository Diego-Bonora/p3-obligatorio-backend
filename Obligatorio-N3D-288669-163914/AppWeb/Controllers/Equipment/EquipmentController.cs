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
    private readonly ICUGetById<EditEquipmentDto> _getById;
    private readonly ICUUpdate<EditEquipmentDto> _update;
    private readonly ICUDelete _delete;

    public EquipmentController(
        ICUAdd<AddEquipmentDto> add,
        ICUGetAll<ListEquipmentDto> getAll,
        ICUGetById<EditEquipmentDto> getById,
        ICUUpdate<EditEquipmentDto> update,
        ICUDelete delete
    )
    {
        _add = add;
        _getAll = getAll;
        _getById = getById;
        _update = update;
        _delete = delete;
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

    [Loged]
    [Admin]
    public IActionResult Edit(int id)
    {
        try
        {
            var dto = _getById.Ejecutar(id);
            var vm = new VMEquipment
            {
                Id = dto.Id,
                Type = dto.Type,
                Brand = dto.Brand,
                Model = dto.Model,
                Stock = dto.Stock,
                Opening = dto.Opening,
                FocalRatio = dto.FocalRatio,
                FocalDistance = dto.FocalDistance,
                Weight = dto.Weight,
                SensorType = dto.SensorType,
                Resolution = dto.Resolution,
                PixelSize = dto.PixelSize,
                FrameType = dto.FrameType,
                Payload = dto.Payload,
                Computerized = dto.Computerized,
                Diameter = dto.Diameter,
                ViewingAngle = dto.ViewingAngle
            };
            ViewBag.Types = new List<string> { "Telescope", "Camera", "Mount", "Eyepiece" };
            ViewBag.SensorTypes = new List<string> { "CMOS", "CCD" };
            ViewBag.FrameTypes = new List<string> { "Equatorial", "AltAzimuth", "Hybrid" };
            return View(vm);
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return RedirectToAction("Index", "Equipment");
        }
    }

    [HttpPost]
    public IActionResult Edit(VMEquipment vm)
    {
        try
        {
            var dto = new EditEquipmentDto(vm.Id, vm.Type, vm.Brand, vm.Model, vm.Stock,
                vm.Opening, vm.FocalRatio, vm.FocalDistance, vm.Weight,
                vm.SensorType, vm.Resolution, vm.PixelSize,
                vm.FrameType, vm.Payload, vm.Computerized,
                vm.Diameter, vm.ViewingAngle);
            _update.Ejecutar(dto);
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

    [HttpPost]
    [Loged]
    [Admin]
    public IActionResult Delete(int id)
    {
        try
        {
            _delete.Ejecutar(id);
            return RedirectToAction("Index", "Equipment");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            return RedirectToAction("Index", "Equipment");
        }
    }
}
