using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface IFlightsRepository : ISupportsReadRepository<FlightDao, Guid>, ISupportsWriteRepository<FlightDao, Guid>
{
}