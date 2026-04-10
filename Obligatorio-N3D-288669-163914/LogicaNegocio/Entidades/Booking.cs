namespace LogicaNegocio.Entidades;

public class Booking
{
    public int Id { get; set; }
    public VODate ObservationDate { get; set; }
    public Loan Loan { get; set; }
    public CelestialObject CelestialObject { get; set; }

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

    public void Validate()
    {
        
    }
}