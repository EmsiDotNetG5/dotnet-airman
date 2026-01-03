using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Databaase.Bookings;

internal class BookingRepository : RepositoryBase<UnitOfWork, BookingDao, Guid>, IBookingsRepository
{
    protected BookingRepository(UnitOfWork context) : base(context)
    {
    }
}