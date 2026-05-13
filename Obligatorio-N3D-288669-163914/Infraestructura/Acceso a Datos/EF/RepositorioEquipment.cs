using LogicaNegocio.Entidades;
using LogicaNegocio.InterfacesRepositorio;

namespace Infraestructura.Acceso_a_Datos.EF;

public class RepositorioEquipment : IRepositorioEquipment
{
    private readonly Context _context;

    public RepositorioEquipment(Context context)
    {
        _context = context;
    }


    public void Add(Equipment obj)
    {
        _context.Equipments.Add(obj);
        _context.SaveChanges();
    }

    public IEnumerable<Equipment> GetAll()
    {
        return _context.Equipments.ToList();
    }

    public Equipment? GetByBrandAndModel(string brand, string model)
    {
        return _context.Equipments.FirstOrDefault(e => e.Brand.Value == brand && e.Model.Value == model);
    }

    public Equipment? GetById(int id)
    {
        return _context.Equipments.FirstOrDefault(e => e.Id == id);
    }

    public void Update(Equipment obj)
    {
        _context.Equipments.Update(obj);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var equipo = _context.Equipments.FirstOrDefault(e => e.Id == id);
        if (equipo != null)
        {
            _context.Equipments.Remove(equipo);
            _context.SaveChanges();
        }
    }
}