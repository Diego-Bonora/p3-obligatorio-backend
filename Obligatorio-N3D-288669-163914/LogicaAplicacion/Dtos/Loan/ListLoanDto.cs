namespace LogicaAplicacion.Dtos.Loan;

public record ListLoanDto(
    int Id,
    int MemberId,
    string MemberFullName,
    string TelescopeName,
    string MountName,
    string? CameraName,
    string? EyepieceName,
    DateTime StartDate,
    DateTime EndDate,
    string Status
);
