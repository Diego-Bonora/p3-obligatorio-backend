namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICUWithLog<T>
{
    void Ejecutar(T obj, string coordinatorUsername);
}