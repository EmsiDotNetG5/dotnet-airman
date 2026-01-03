using EMSI.AirMan.Infrastructure.Abstractions;
using EMSI.AirMan.Infrastructure.DAO;
using Microsoft.EntityFrameworkCore;

namespace EMSI.AirMan.Infrastructure.Databaase.Passengers;

internal class PassengersRepository : RepositoryBase<UnitOfWork, PassengerDao, Guid>, IPassengersRepository
{
    protected PassengersRepository(UnitOfWork context) : base(context)
    {
    }

    public async Task ClearInactivePassengersAsync(int durationInDays)
    {
        await base.Context.Database.ExecuteSqlRawAsync(
            "DELETE FROM [passenger] WHERE creation_date < DateAdd(day, now(), {durationInDays})");
    }
}