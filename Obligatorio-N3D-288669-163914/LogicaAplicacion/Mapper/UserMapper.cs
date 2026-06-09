using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;

namespace LogicaAplicacion.Mappers;

public static class UserMapper
{
    public static ListCoordinatorDto ToCoordinatorDto(Coordinator c)
        => new(c.Id, c.Name.Value, c.LastName.Value);

    public static ListMemberDto ToMemberDto(Member m)
        => new(m.Id, m.Name.Value, m.LastName.Value);

    public static LoginResponseDto ToLoginResponseDto(User user)
        => new(user.Id, user.Username.Value, user.GetType().Name);

    public static User FromDto(AddUserDto userDto)
    {
        return userDto.Role switch
        {
            "Administrator" => new Administrator(0, new VOName(userDto.Name), new VOLastName(userDto.LastName),
                new VOPhone(userDto.Phone), new VOEmail(userDto.Email), new VOPassword(userDto.Password),
                new VOUsername(userDto.Username)),
            "Coordinator" => new Coordinator(0, new VOName(userDto.Name), new VOLastName(userDto.LastName),
                new VOPhone(userDto.Phone), new VOEmail(userDto.Email), new VOPassword(userDto.Password),
                new VOUsername(userDto.Username)),
            "Member" => new Member(0, new VOName(userDto.Name), new VOLastName(userDto.LastName),
                new VOPhone(userDto.Phone), new VOEmail(userDto.Email), new VOPassword(userDto.Password),
                new VOUsername(userDto.Username)),
            _ => throw new RolInvalidException("Rol inválido")
        };
    }

    public static AddUserDto ToDto(User userDto)
    {
        return new AddUserDto(
            userDto.Id,
            userDto.Name.Value,
            userDto.LastName.Value,
            userDto.Phone.Value,
            userDto.Email.Value,
            userDto.Password.Value,
            userDto.Username.Value,
            userDto.GetType().Name
        );
    }

    public static IEnumerable<AddUserDto> ToListDto(IEnumerable<User> users)
    {
        var lista = new List<AddUserDto>();
        foreach (var user in users)
            lista.Add(ToDto(user));
        return lista;
    }
}