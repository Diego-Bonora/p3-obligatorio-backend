using Infraestructura.Excepciones;

namespace Infraestructura.Acceso_a_Datos.EF.Excepciones;

public class NotFoundException : InfraestructuraExcepcion
{
    public NotFoundException()
    {
    }

    public NotFoundException(string mensaje) : base(mensaje)
    {
    }

    public override int StatusCode()
    {
        return 404;
    }
}