namespace EMSI.AirMan.Presentation.DTO;

public class BookingDto
{
    public Guid Id { get; set; }
    public DateTime CreationDate { get; set; }
    public decimal Price { get; set; }
    public int SeatNumber { get; set; }
    public FlightDto Flight { get; set; }
    public DateTime? CheckingDate { get; set; }
    public DateTime? CancellationDate { get; set; }
}