namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICUGetById<T>
{
    T Ejecutar(int id);
}