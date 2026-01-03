using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface IPassengerDetailsRepository : ISupportsReadRepository<PassengerDetailsDao, Guid>
{
}