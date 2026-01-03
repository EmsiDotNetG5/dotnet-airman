namespace EMSI.AirMan.Infrastructure.Abstractions;

public interface ISupportsWriteRepository<T, in TPk> where T : class where TPk : struct
{
    Task<T> AddAsync(T entity);
    void Update(T entity);
    Task DeleteAsync(TPk id);
}