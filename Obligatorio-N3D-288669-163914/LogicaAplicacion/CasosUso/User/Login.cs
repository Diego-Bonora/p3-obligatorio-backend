using LogicaAplicacion.Dtos.User;
using LogicaAplicacion.Mappers;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.User;

public class Login : ICULogin<LoginDto, LoginResponseDto>
{
    private readonly IRepositorioUser _repo;

    public Login(IRepositorioUser repo)
    {
        _repo = repo;
    }

    public LoginResponseDto Ejecutar(LoginDto dtoLogin)
    {
        if (dtoLogin == null) throw new NullDataException("User no puede ser null");

        var user = _repo.GetByUsername(dtoLogin.Username);
        if (user == null || user.Password.Value != dtoLogin.Password)
            throw new UserNotFoundException("Usuario o contraseña incorrectos");

        return UserMapper.ToLoginResponseDto(user);
    }
}