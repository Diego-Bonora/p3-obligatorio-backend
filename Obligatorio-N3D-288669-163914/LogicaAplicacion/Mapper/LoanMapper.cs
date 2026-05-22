using LogicaAplicacion.Dtos.Loan;
using LoanEntity = LogicaNegocio.Entidades.Loan;

namespace LogicaAplicacion.Mappers;

public static class LoanMapper
{
    public static ListLoanDto ToDto(LoanEntity loan)
    {
        return new ListLoanDto(
            loan.Id,
            loan.Member.Id,
            $"{loan.Member.Name.Value} {loan.Member.LastName.Value}",
            $"{loan.Telescope.Brand.Value} {loan.Telescope.Model.Value}",
            $"{loan.Mount.Brand.Value} {loan.Mount.Model.Value}",
            loan.Camera != null ? $"{loan.Camera.Brand.Value} {loan.Camera.Model.Value}" : null,
            loan.Eyepiece != null ? $"{loan.Eyepiece.Brand.Value} {loan.Eyepiece.Model.Value}" : null,
            loan.StartDate.Value,
            loan.EndDate.Value,
            loan.Status.GetType().Name
        );
    }

    public static IEnumerable<ListLoanDto> ToListDto(IEnumerable<LoanEntity> loans)
    {
        return loans.Select(ToDto);
    }
}
