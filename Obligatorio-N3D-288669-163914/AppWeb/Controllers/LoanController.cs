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
    private readonly ICUGetAll<ListLoanDto> _getAllLoans;
    private readonly ICUUpdate<int> _returnLoan;

    public LoanController(
        ICUAdd<AddLoanDto> addLoan,
        ICUGetAll<ListEquipmentDto> getAllEquipment,
        ICUGetAll<ListMemberDto> getAllMembers,
        ICUGetById<EditEquipmentDto> getEquipmentById,
        ICUGetAll<ListLoanDto> getAllLoans,
        ICUUpdate<int> returnLoan)
    {
        _addLoan = addLoan;
        _getAllEquipment = getAllEquipment;
        _getAllMembers = getAllMembers;
        _getEquipmentById = getEquipmentById;
        _getAllLoans = getAllLoans;
        _returnLoan = returnLoan;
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

    [Loged]
    [Coordinator]
    public IActionResult Return(int? memberId)
    {
        ViewBag.Members = _getAllMembers.Ejecutar().ToList();
        ViewBag.SelectedMemberId = memberId;

        if (memberId.HasValue)
        {
            var activeLoans = _getAllLoans.Ejecutar()
                .Where(l => l.MemberId == memberId.Value && l.Status == "OnLoan")
                .ToList();
            return View(activeLoans);
        }

        return View(Enumerable.Empty<ListLoanDto>());
    }

    [HttpPost]
    [Loged]
    [Coordinator]
    public IActionResult ConfirmReturn(int id, int memberId)
    {
        try
        {
            _returnLoan.Ejecutar(id);
            return RedirectToAction("Return", new { memberId });
        }
        catch (Exception ex)
        {
            ViewBag.Error = ex.Message;
            ViewBag.Members = _getAllMembers.Ejecutar().ToList();
            ViewBag.SelectedMemberId = memberId;
            var activeLoans = _getAllLoans.Ejecutar()
                .Where(l => l.MemberId == memberId && l.Status == "OnLoan")
                .ToList();
            return View("Return", activeLoans);
        }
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
