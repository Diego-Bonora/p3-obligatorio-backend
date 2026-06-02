using LogicaAplicacion.Dtos.Loan;
using LoanEntity = LogicaNegocio.Entidades.Loan;

namespace LogicaAplicacion.Mappers;

public static class ActiveLoanMapper
{
    public static ListActiveLoanDto ToDto(LoanEntity loan)
    {
        return new ListActiveLoanDto(
            loan.Id,
            $"{loan.Telescope.Brand.Value} {loan.Telescope.Model.Value}",
            loan.StartDate.Value,
            loan.EndDate.Value);
    }

    public static IEnumerable<ListActiveLoanDto> ToListDto(IEnumerable<LoanEntity> loans)
    {
        return loans.Select(ToDto);
    }
}
