using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.ListaMemoria;

public class RepositorioEquipment : IRepositorioEquipment
{
    private static readonly List<Equipment> _equipos = new();

    public void Add(Equipment obj)
    {
        _equipos.Add(obj);
    }

    public Equipment? GetByBrandAndModel(string brand, string model)
    {
        return _equipos.FirstOrDefault(e => e.Brand.Value == brand && e.Model.Value == model);
    }

    public IEnumerable<Equipment> GetAll()
    {
        return _equipos;
    }
}