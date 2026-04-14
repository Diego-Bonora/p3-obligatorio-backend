using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.ListaMemoria;

public class RepositorioUser: IRepositorioUser 
{
    
    private static List<User> _usuarios = new List<User>();
    
    public User? GetByUsername(string username)
    {                                   
        foreach (var user in _usuarios)                                                                                                                                                                                           
        {                                                                                                                                                                                                                            
            if (user.Username.Value== username)                                                                                                                                                                                  
                return user;
        }                                                                                                                                                                                                                            
        return null;

    } 
}