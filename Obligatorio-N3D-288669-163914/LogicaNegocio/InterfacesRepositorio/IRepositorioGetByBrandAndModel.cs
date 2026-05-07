namespace LogicaNegocio.InterfacesRepositorio;

                                                                                                                      
public interface IRepositorioGetByBrandAndModel<T>                                                                                                                   
{                                                                                                                                                                    
    T? GetByBrandAndModel(string brand, string model);                                                                                                               
} 