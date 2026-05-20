using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones.Loan;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Loan;

public class ReturnLoan : ICUUpdate<int>
{
    private readonly IRepositorioLoan _repoLoan;
    private readonly IRepositorioEquipment _repoEquipment;

    public ReturnLoan(IRepositorioLoan repoLoan, IRepositorioEquipment repoEquipment)
    {
        _repoLoan = repoLoan;
        _repoEquipment = repoEquipment;
    }

    public void Ejecutar(int id)
    {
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
    }
}
