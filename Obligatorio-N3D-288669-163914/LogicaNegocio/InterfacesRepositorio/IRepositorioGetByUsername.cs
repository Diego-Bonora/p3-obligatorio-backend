namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioGetByUsername <T>
{
    T? GetByUsername(string username);
}