namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICULogin<TInput, TOutput>
{
    TOutput Ejecutar(TInput obj);
}