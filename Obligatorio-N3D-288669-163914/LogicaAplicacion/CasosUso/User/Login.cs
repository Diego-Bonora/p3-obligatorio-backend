using LogicaAplicacion.Dtos.User;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.User;

public class Login: ICULogin<LoginDto>
{
    private IRepositorioUser _repo;     
    public Login(IRepositorioUser repo) 
    {
        _repo = repo;                                                                                                                                                                                                            
    }
    public void Ejecutar(LoginDto dtoLogin)
    {
        if (dtoLogin == null)
        {
            throw new NullDataException("User no puede ser null");
        }
        var user = _repo.GetByUsername(dtoLogin.Username);
        if (user == null)
            throw new UserNotFoundException("Usuario no encontrado");
        if (user.Password.Value != dtoLogin.Password)                                                                                                                                                                                 
            throw new PasswordInvalidException("Contraseña incorrecta");

    }
    
    
    
    
}