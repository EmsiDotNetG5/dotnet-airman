namespace EMSI.AirMan.Presentation.DTO;

public class FlightDto
{
    public Guid Id { get; set; }
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    public string DepartureFrom { get; set; }
    public string ArrivalTo { get; set; }
    public int TotalSeats { get; set; }
    public int AvailableSeats { get; set; }
    public int PlaneNumber { get; set; }
    public decimal Price { get; set; }
    public FlightCategoryEnumDto Category { get; set; }
    public FlightStatusEnumDto Status { get; set; }
    public bool DirectFlight { get; set; }
}