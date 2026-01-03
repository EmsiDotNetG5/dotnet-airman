using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface IBookingsRepository : ISupportsReadRepository<BookingDao, Guid>, ISupportsWriteRepository<BookingDao, Guid>
{
}