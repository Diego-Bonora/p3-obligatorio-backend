namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICUGetAll<T>
{
    IEnumerable<T> Ejecutar();
}