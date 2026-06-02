namespace LogicaNegocio.Excepciones;

public class BookingDateOutOfRangeException : LogicaNegocioException
{
    public BookingDateOutOfRangeException() { }
    public BookingDateOutOfRangeException(string? message) : base(message) { }
}
