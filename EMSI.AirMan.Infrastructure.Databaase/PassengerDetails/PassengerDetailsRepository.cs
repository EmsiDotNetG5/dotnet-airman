using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Databaase.PassengerDetails;

internal class PassengerDetailsRepository : RepositoryBase<UnitOfWork, PassengerDetailsDao, Guid>, IPassengerDetailsRepository
{
    protected PassengerDetailsRepository(UnitOfWork context) : base(context)
    {
    }
}