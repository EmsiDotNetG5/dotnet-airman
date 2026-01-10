using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Databaase.Flights;

internal class FlightsRepository : RepositoryBase<UnitOfWork, FlightDao, Guid>, IFlightsRepository
{
    public FlightsRepository(UnitOfWork context) : base(context)
    {
    }
}