using LogicaAplicacion.Dtos.Booking;
using LogicaNegocio.Excepciones;
using LogicaNegocio.Excepciones.Loan;
using LogicaNegocio.InterfacesCasoDeUso;
using LogicaNegocio.InterfacesRepositorio;
using LogicaNegocio.Entidades;
using BookingEntity = LogicaNegocio.Entidades.Booking;

namespace LogicaAplicacion.CasosUso.Booking;

public class AddBooking : ICUAdd<AddBookingDto>
{
    private readonly IRepositorioBooking _repoBooking;
    private readonly IRepositorioLoan _repoLoan;
    private readonly IRepositorioCelestialObject _repoCelestialObject;

    public AddBooking(IRepositorioBooking repoBooking, IRepositorioLoan repoLoan, IRepositorioCelestialObject repoCelestialObject)
    {
        _repoBooking = repoBooking;
        _repoLoan = repoLoan;
        _repoCelestialObject = repoCelestialObject;
    }

    public void Ejecutar(AddBookingDto dto)
    {
        var loan = _repoLoan.GetById(dto.LoanId)
            ?? throw new LoanNotFoundException("Préstamo no encontrado.");

        var celestialObject = _repoCelestialObject.GetById(dto.CelestialObjectId)
            ?? throw new CelestialObjectNotFoundException("Objeto celeste no encontrado.");

        var booking = new BookingEntity(
            0,
            new VODate(dto.ObservationDate),
            loan,
            celestialObject,
            dto.AIIndicator,
            dto.AIDetail);

        _repoBooking.Add(booking);
    }
}
