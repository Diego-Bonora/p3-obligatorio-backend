using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.Acceso_a_Datos.EF;

public class RepositorioUser : IRepositorioUser
{
    private readonly Context _context;

    public RepositorioUser(Context context)
    {
        _context = context;
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
        _context.SaveChanges();
    }

    public User? GetByUsername(string username)
    {
        return _context.Users.FirstOrDefault(u => u.Username.Value == username);
    }
}