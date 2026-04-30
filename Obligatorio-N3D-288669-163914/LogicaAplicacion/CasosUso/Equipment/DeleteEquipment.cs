using LogicaNegocio.Excepciones;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;

namespace LogicaAplicacion.CasosUso.Equipment;

public class DeleteEquipment : ICUDelete
{
    private readonly IRepositorioEquipment _repo;

    public DeleteEquipment(IRepositorioEquipment repo)
    {
        _repo = repo;
    }

    public void Ejecutar(int id)
    {
        var existente = _repo.GetById(id);
        if (existente == null)
            throw new EquipmentNotFoundException("No se encontró el equipo a eliminar");
        _repo.Delete(id);
    }
}
