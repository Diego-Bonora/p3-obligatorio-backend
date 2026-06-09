namespace LogicaAplicacion.Dtos.User;

public record AddUserDto(int Id, string? Name, string? LastName, string? Phone, string? Email, string? Password, string? Username, string? Role)
{
}