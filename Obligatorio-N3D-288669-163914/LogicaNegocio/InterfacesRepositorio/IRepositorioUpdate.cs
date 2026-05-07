namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioUpdate<T>
{
    void Update(T obj);
}