
namespace LogicaNegocio.Excepciones
{
    public class BrandInvalidException : LogicaNegocioException
    {
        public BrandInvalidException() { }

        public BrandInvalidException(string? message) : base(message) { }
    }
}
