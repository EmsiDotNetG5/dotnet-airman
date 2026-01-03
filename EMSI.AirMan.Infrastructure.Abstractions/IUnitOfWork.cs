namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface IUnitOfWork
{
    Task<int> CommitAsync();
}