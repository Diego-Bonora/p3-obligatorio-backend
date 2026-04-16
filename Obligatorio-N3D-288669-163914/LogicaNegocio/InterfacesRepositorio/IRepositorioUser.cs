using LogicaNegocio.Entidades;

namespace LogicaNegocio.InterfacesRepositorio;

public interface IRepositorioUser:
    IRepositorioGetByUsername<User>,
    IRepositorioAdd<User>
{ }