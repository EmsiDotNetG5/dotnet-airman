namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface ISupportsReadRepository<T, in TPk> where T : class where TPk : struct
{
    Task<T?> GetByIdAsync(TPk id);
    Task<IReadOnlyCollection<T>> GetAllAsync();
    IQueryable<T> GetAllQueryable();
}