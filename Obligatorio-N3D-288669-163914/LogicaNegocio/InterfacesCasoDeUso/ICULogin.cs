using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICULogin<T>
{
    User Ejecutar(T obj);
}