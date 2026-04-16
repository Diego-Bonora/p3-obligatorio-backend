using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.User;

public class AddUser : ICUAdd<AddUserDto>
{
    private readonly IRepositorioUser _repo;

    public AddUser(IRepositorioUser repo)
    {
        _repo = repo;
    }

    public void Ejecutar(AddUserDto dto)
    {
        if (dto == null) throw new NullDataException("El usuario no puede ser nulo");

        LogicaNegocio.Entidades.User user = dto.Role switch
        {
            "Administrator" => new Administrator(0,
                new VOName(dto.Name),
                new VOLastName(dto.LastName),
                new VOPhone(dto.Phone),
                new VOEmail(dto.Email),
                new VOPassword(dto.Password),
                new VOUsername(dto.Username)),
            "Coordinator" => new Coordinator(0,
                new VOName(dto.Name),
                new VOLastName(dto.LastName),
                new VOPhone(dto.Phone),
                new VOEmail(dto.Email),
                new VOPassword(dto.Password),
                new VOUsername(dto.Username)),
            "Member" => new Member(0,
                new VOName(dto.Name),
                new VOLastName(dto.LastName),
                new VOPhone(dto.Phone),
                new VOEmail(dto.Email),
                new VOPassword(dto.Password),
                new VOUsername(dto.Username)),
            _ => throw new RolInvalidException()
        };

        _repo.Add(user);
    }
}