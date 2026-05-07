using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioEquipment :
    IRepositorioAdd<Equipment>,
    IRepositorioGetByBrandAndModel<Equipment>,
    IRepositorioGetAll<Equipment>,
    IRepositorioGetById<Equipment>,
    IRepositorioUpdate<Equipment>,
    IRepositorioDelete<Equipment>
{
}