#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider adding the 'required' modifier or declaring as nullable.
namespace EMSI.AirMan.Infrastructure.DAO;

public class PassengerDetailsDao
{
    public Guid Id { get; set; }
    public Guid PassengerId { get; set; }
    public PassengerDao Passenger { get; set; }
    public int TotalReservations { get; set; }
    public DateTime? LastBooking { get; set; }
    public decimal TotalPaidAmount { get; set; }
}