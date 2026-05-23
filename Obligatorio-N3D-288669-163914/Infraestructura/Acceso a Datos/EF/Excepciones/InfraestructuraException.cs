using LogicaNegocio.Excepciones;

namespace Infraestructura.Excepciones;

public abstract class InfraestructuraExcepcion : Exception
{
    private readonly string _message;

    public InfraestructuraExcepcion()
    {
    }

    public InfraestructuraExcepcion(string mensaje) : base(mensaje)
    {
        _message = mensaje;
    }

    public abstract int StatusCode();

    public Error Error()
    {
        return new Error(StatusCode(), _message);
    }
}