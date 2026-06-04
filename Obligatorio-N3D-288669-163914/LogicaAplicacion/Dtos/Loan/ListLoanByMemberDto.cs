namespace LogicaAplicacion.Dtos.Loan;

public record ListLoanByMemberDto(
    int Id,
    string TelescopeName,
    string MountName,                                                                                                                                                                                                            
    string? CameraName,
    string? EyepieceName,                                                                                                                                                                                                        
    DateTime StartDate,
    DateTime EndDate,                                                                                                                                                                                                            
    string Status,                                                                                                                                                                                                               
    bool Atrasado
); 