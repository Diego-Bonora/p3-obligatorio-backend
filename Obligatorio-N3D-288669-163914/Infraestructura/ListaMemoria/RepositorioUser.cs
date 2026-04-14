using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.ListaMemoria;

public class RepositorioUser: IRepositorioUser
{

    private static List<User> _usuarios = new List<User>()
    {
        new User(
            1,
            new VOName("Juan"),
            new VOLastName("Perez"),
            new VOPhone("099123456"),
            new VOEmail("juan@gmail.com"),
            new VOPassword("Password1!"),
            new VOUsername("juan"),
            new Member()
        )
    };
    
    public User? GetByUsername(String username)
    {                                   
        foreach (var user in _usuarios)                                                                                                                                                                                           
        {                                                                                                                                                                                                                            
            if (user.Username.Value== username)                                                                                                                                                                                  
                return user;
        }                                                                                                                                                                                                                            
        return null;

    } 
}