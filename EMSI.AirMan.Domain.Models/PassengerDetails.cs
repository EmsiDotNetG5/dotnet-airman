namespace EMSI.AirMan.Domain.Models;

public class PassengerDetails
{
    public Guid Id { get; set; }
    public Guid PassengerId { get; set; }
    public Passenger Passenger { get; set; }
    public int TotalReservations { get; set; }
    public DateTime LastBooking { get; set; }
    public decimal TotalPaidAmount { get; set; }
}