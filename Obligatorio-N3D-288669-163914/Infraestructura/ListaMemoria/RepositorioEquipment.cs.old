using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.ListaMemoria;

public class RepositorioEquipment : IRepositorioEquipment
{
    private static readonly List<Equipment> _equipos = new();

    public void Add(Equipment obj)
    {
        obj.Id = _equipos.Count > 0 ? _equipos.Max(e => e.Id) + 1 : 1;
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

    public Equipment? GetById(int id)
    {
        return _equipos.FirstOrDefault(e => e.Id == id);
    }

    public void Update(Equipment obj)
    {
        var index = _equipos.FindIndex(e => e.Id == obj.Id);
        _equipos[index] = obj;
    }

    public void Delete(int id)
    {
        var equipo = _equipos.FirstOrDefault(e => e.Id == id);
        if (equipo != null) _equipos.Remove(equipo);
    }
}
