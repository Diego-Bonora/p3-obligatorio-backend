namespace LogicaNegocio.Entidades;

public class Booking
{
    private Booking()
    {
    }

    public Booking(int id, VODate observationDate, Loan loan, CelestialObject celestialObject)
    {
        Id = id;
        ObservationDate = observationDate;
        Loan = loan;
        CelestialObject = celestialObject;
        Validate();
    }

    public int Id { get; private set; }
    public VODate ObservationDate { get; private set; }
    public Loan Loan { get; private set; }
    public CelestialObject CelestialObject { get; private set; }

    public void Validate()
    {
    }
}