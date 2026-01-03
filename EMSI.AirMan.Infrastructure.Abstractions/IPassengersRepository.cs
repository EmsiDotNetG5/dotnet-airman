using EMSI.AirMan.Infrastructure.DAO;

namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface IPassengersRepository : ISupportsReadRepository<PassengerDao, Guid>, ISupportsWriteRepository<PassengerDao, Guid>
{
    Task ClearInactivePassengersAsync(int durationInDays);
}