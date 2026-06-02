namespace LogicaAplicacion.Dtos.Booking;

public record AddBookingDto(int LoanId, int CelestialObjectId, DateTime ObservationDate, string AIIndicator, string AIDetail);
