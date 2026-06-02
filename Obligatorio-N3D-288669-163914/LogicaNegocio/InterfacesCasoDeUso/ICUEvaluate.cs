namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICUEvaluate<TIn, TOut>
{
    TOut Ejecutar(TIn dto);
}
