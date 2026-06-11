using LogicaAplicacion.Dtos.Loan;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.Excepciones.Loan;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;
using LoanEntity = LogicaNegocio.Entidades.Loan;

namespace LogicaAplicacion.CasosUso.Loan;

public class AddLoan : ICUWithLog<AddLoanDto>
{
    private readonly IRepositorioAudit _repoAudit;
    private readonly IRepositorioEquipment _repoEquipment;
    private readonly IRepositorioLoan _repoLoan;
    private readonly IRepositorioUser _repoUser;


    public AddLoan(IRepositorioLoan repoLoan, IRepositorioEquipment repoEquipment, IRepositorioUser repoUser,
        IRepositorioAudit repoAudit)
    {
        _repoLoan = repoLoan;
        _repoEquipment = repoEquipment;
        _repoUser = repoUser;
        _repoAudit = repoAudit;
    }

    public void Ejecutar(AddLoanDto dto, string coordinatorUsername)
    {
        if (dto.TelescopeId == 0)
            throw new NullDataException("Seleccione un telescopio");
        if (dto.MountId == 0)
            throw new NullDataException("Seleccione una montura");
        if (dto.MemberId == 0)
            throw new NullDataException("Seleccione un socio");

        var coordinator = _repoUser.GetByUsername(coordinatorUsername) as Coordinator
                          ?? throw new UnauthorizedException("Solo un coordinador puede realizar esta acción");

        var telescope = _repoEquipment.GetById(dto.TelescopeId) as Telescope
                        ?? throw new EquipmentNotFoundException("Telescopio no encontrado");

        if (telescope.Stock.Value == 0)
            throw new EquipmentNotAvailableException("El telescopio no tiene disponibilidad");

        var mount = _repoEquipment.GetById(dto.MountId) as Mount
                    ?? throw new EquipmentNotFoundException("Montura no encontrada");

        if (mount.Stock.Value == 0)
            throw new EquipmentNotAvailableException("La montura no tiene disponibilidad");

        Camera? camera = null;
        if (dto.CameraId.HasValue)
        {
            camera = _repoEquipment.GetById(dto.CameraId.Value) as Camera
                     ?? throw new EquipmentNotFoundException("Cámara no encontrada");
            if (camera.Stock.Value == 0)
                throw new EquipmentNotAvailableException("La cámara no tiene disponibilidad");
        }

        Eyepiece? eyepiece = null;
        if (dto.EyepieceId.HasValue)
        {
            eyepiece = _repoEquipment.GetById(dto.EyepieceId.Value) as Eyepiece
                       ?? throw new EquipmentNotFoundException("Ocular no encontrado");
            if (eyepiece.Stock.Value == 0)
                throw new EquipmentNotAvailableException("El ocular no tiene disponibilidad");
        }

        var member = _repoUser.GetById(dto.MemberId) as Member
                     ?? throw new UserNotFoundException("Socio no encontrado");

        var loan = new LoanEntity(0,
            new VODate(dto.StartDate),
            new VODate(dto.EndDate),
            member, telescope, mount, camera, eyepiece);

        telescope.DecrementStock();
        _repoEquipment.Update(telescope);

        mount.DecrementStock();
        _repoEquipment.Update(mount);

        if (camera != null)
        {
            camera.DecrementStock();
            _repoEquipment.Update(camera);
        }

        if (eyepiece != null)
        {
            eyepiece.DecrementStock();
            _repoEquipment.Update(eyepiece);
        }

        _repoLoan.Add(loan);
        _repoAudit.Add(new Audit(
            new VODate(DateTime.Now),
            "Alta de préstamo",
            coordinator.Id,
            loan.Id,
            "Loan"
        ));
    }
}