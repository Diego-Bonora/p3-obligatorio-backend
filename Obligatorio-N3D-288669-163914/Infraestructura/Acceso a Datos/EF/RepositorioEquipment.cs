using Infraestructura.Acceso_a_Datos.EF.Excepciones;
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
        var equipment = _context.Equipments.FirstOrDefault(e => e.Id == id);
        if (equipment == null)
            throw new NotFoundException($"El equipo con id {id} no encontrado");
        if (equipment is Mount mount)
            _context.Entry(mount).Reference(m => m.FrameType).Load();
        return equipment;
    }

    public void Update(Equipment obj)
    {
        var local = _context.Equipments.Local.FirstOrDefault(e => e.Id == obj.Id);
        if (local != null)
            _context.Entry(local).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
        _context.Equipments.Update(obj);
        _context.SaveChanges();
    }

    public void Delete(int id)
    {
        var equipo = _context.Equipments.FirstOrDefault(e => e.Id == id);
        if (equipo == null)
            throw new NotFoundException($"El equipo con id {id} no encontrado");
        _context.Equipments.Remove(equipo);
        _context.SaveChanges();
    }
}