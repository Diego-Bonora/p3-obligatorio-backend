namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICUGetAllById<T>
{
    IEnumerable<T> Ejecutar(int id);
}