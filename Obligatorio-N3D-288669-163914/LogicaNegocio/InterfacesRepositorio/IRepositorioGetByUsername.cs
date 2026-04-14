using LogicaNegocio.Excepciones;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioGetByUsername <T>
{
    T? GetByUsername(String username);
}