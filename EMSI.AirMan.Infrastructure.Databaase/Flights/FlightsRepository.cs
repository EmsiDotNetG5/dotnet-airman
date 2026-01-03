using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Databaase.Flights;

internal class FlightsRepository : RepositoryBase<UnitOfWork, FlightDao, Guid>, IFlightsRepository
{
    protected FlightsRepository(UnitOfWork context) : base(context)
    {
    }
}