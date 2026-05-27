using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.Excepciones.Loan;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class ReturnLoan : ICUWithLog<int>
{
    private readonly IRepositorioAudit _repoAudit;
    private readonly IRepositorioEquipment _repoEquipment;
    private readonly IRepositorioLoan _repoLoan;
    private readonly IRepositorioUser _repoUser;


    public ReturnLoan(IRepositorioLoan repoLoan, IRepositorioEquipment repoEquipment, IRepositorioAudit repoAudit,
        IRepositorioUser repoUser)
    {
        _repoLoan = repoLoan;
        _repoEquipment = repoEquipment;
        _repoAudit = repoAudit;
        _repoUser = repoUser;
    }

    public void Ejecutar(int id, string coordinatorUsername)
    {
        var coordinator = _repoUser.GetByUsername(coordinatorUsername) as Coordinator
                          ?? throw new UnauthorizedException("Solo un coordinador puede realizar esta acción");

        var loan = _repoLoan.GetById(id)
                   ?? throw new LoanNotFoundException("Préstamo no encontrado.");

        if (loan.Status is Returned)
            throw new LoanAlreadyReturnedException("El préstamo ya fue devuelto.");

        loan.Status = new Returned(0);

        loan.Telescope.IncrementStock();
        _repoEquipment.Update(loan.Telescope);

        loan.Mount.IncrementStock();
        _repoEquipment.Update(loan.Mount);

        if (loan.Camera != null)
        {
            loan.Camera.IncrementStock();
            _repoEquipment.Update(loan.Camera);
        }

        if (loan.Eyepiece != null)
        {
            loan.Eyepiece.IncrementStock();
            _repoEquipment.Update(loan.Eyepiece);
        }

        _repoLoan.Update(loan);

        _repoAudit.Add(new Audit(
            new VODate(DateTime.Now),
            "Devolución de préstamo",
            coordinatorUsername,
            id,                                 
            "Loan"

        ));
    }
}