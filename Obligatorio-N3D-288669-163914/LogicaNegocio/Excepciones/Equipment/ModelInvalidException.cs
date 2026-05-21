
namespace LogicaNegocio.Excepciones
{    
	public class ModelInvalidException : LogicaNegocioException
	{
	    public ModelInvalidException() { }

    	public ModelInvalidException(string? message) : base(message) { }
	}
}
