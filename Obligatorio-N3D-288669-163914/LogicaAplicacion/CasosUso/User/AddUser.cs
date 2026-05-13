using LogicaAplicacion.Dtos.User;
using LogicaAplicacion.Mappers;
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
        _repo.Add(UserMapper.FromDto(dto));
    }
}