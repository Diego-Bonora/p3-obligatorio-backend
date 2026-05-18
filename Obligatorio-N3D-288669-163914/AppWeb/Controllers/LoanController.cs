using AppWeb.Filters;
using AppWeb.Models.Loan;
using LogicaAplicacion.Dtos.Equipment;
using LogicaAplicacion.Dtos.Loan;
using LogicaAplicacion.Dtos.User;
using LogicaNegocio.InterfacesCasoDeUso;
using Microsoft.AspNetCore.Mvc;

namespace AppWeb.Controllers;

public class LoanController : Controller
{
    private readonly ICUAdd<AddLoanDto> _addLoan;
    private readonly ICUGetAll<ListEquipmentDto> _getAllEquipment;
    private readonly ICUGetAll<ListMemberDto> _getAllMembers;
    private readonly ICUGetById<EditEquipmentDto> _getEquipmentById;

    public LoanController(
        ICUAdd<AddLoanDto> addLoan,
        ICUGetAll<ListEquipmentDto> getAllEquipment,
        ICUGetAll<ListMemberDto> getAllMembers,
        ICUGetById<EditEquipmentDto> getEquipmentById)
    {
        _addLoan = addLoan;
        _getAllEquipment = getAllEquipment;
        _getAllMembers = getAllMembers;
        _getEquipmentById = getEquipmentById;
    }

    [Loged]
    [Coordinator]
    public IActionResult Add()
    {
        CargarViewBags();
        return View();
    }

    [HttpPost]
    [Loged]
    [Coordinator]
    public IActionResult Add(VMLoan vm)
    {
        try
        {
            var dto = new AddLoanDto(
                vm.StartDate,
                vm.EndDate,
                vm.MemberId,
                vm.TelescopeId,
                vm.MountId,
                vm.CameraId,
                vm.EyepieceId);

            _addLoan.Ejecutar(dto);
            return RedirectToAction("Add");
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            CargarViewBags();
            return View(vm);
        }
    }

    [HttpGet]
    public IActionResult CheckAvailability(int id)
    {
        var equipment = _getEquipmentById.Ejecutar(id);
        if (equipment == null)
            return Json(new { available = false });
        return Json(new { available = equipment.Stock > 0 });
    }

    private void CargarViewBags()
    {
        var equipos = _getAllEquipment.Ejecutar().ToList();
        ViewBag.Telescopes = equipos.Where(e => e.Type == "Telescope").ToList();
        ViewBag.Mounts = equipos.Where(e => e.Type == "Mount").ToList();
        ViewBag.Cameras = equipos.Where(e => e.Type == "Camera").ToList();
        ViewBag.Eyepieces = equipos.Where(e => e.Type == "Eyepiece").ToList();
        ViewBag.Members = _getAllMembers.Ejecutar().ToList();
    }
}
