namespace LogicaNegocio.InterfacesCasoDeUso;

public interface IJwtGenerator<T>
{
    string Ejecutar(T data);
}
