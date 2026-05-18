namespace LogicaAplicacion.Dtos.Loan;

public record AddLoanDto(
    DateTime StartDate,
    DateTime EndDate,
    int MemberId,
    int TelescopeId,
    int MountId,
    int? CameraId,
    int? EyepieceId
);
