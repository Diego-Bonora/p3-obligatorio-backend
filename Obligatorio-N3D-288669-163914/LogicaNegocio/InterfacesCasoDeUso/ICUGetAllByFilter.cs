namespace LogicaNegocio.InterfacesCasoDeUso;

public interface ICUGetAllByFilter<TFilter, TResult>                                                                                                                                                                             
{
    IEnumerable<TResult> Ejecutar(TFilter filter);                                                                                                                                                                               
}               

    