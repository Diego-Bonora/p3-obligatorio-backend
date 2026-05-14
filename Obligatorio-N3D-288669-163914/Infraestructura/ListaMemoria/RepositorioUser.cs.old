using LogicaNegocio.Entidades;
using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.ListaMemoria;

public class RepositorioUser : IRepositorioUser
{
    private static readonly List<User> _usuarios = new()
    {
        new Administrator(
            1,
            new VOName("Juan"),
            new VOLastName("Perez"),
            new VOPhone("099123456"),
            new VOEmail("juan@gmail.com"),
            new VOPassword("Password1!"),
            new VOUsername("juan")
        )
    };

    public User? GetByUsername(string username)
    {
        foreach (var user in _usuarios)
            if (user.Username.Value == username)
                return user;
        return null;
    }

    public void Add(User user)
    {
        _usuarios.Add(user);
    }
}