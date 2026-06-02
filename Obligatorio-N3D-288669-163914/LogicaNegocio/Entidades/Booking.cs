using LogicaNegocio.Excepciones;

namespace LogicaNegocio.Entidades;

public class Booking
{
    private Booking() { }

    public Booking(int id, VODate observationDate, Loan loan, CelestialObject celestialObject, string aiIndicator, string aiDetail)
    {
        Id = id;
        ObservationDate = observationDate;
        Loan = loan;
        CelestialObject = celestialObject;
        AIIndicator = aiIndicator;
        AIDetail = aiDetail;
        Validate();
    }

    public int Id { get; private set; }
    public VODate ObservationDate { get; private set; }
    public Loan Loan { get; private set; }
    public CelestialObject CelestialObject { get; private set; }
    public string AIIndicator { get; private set; }
    public string AIDetail { get; private set; }

    public void Validate()
    {
        if (Loan.Status is not OnLoan)
            throw new LoanNotActiveForBookingException("El préstamo no está activo (EN PRÉSTAMO).");

        var obsDate = ObservationDate.Value.Date;
        if (obsDate < Loan.StartDate.Value.Date || obsDate > Loan.EndDate.Value.Date)
            throw new BookingDateOutOfRangeException("La fecha de observación debe estar dentro del período del préstamo.");
    }
}
