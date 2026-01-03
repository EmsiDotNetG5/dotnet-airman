using EMSI.AirMan.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EMSI.AirMan.Infrastructure.Databaase;

public class RepositoryBase<TDbContext, T, TPk> : ISupportsReadRepository<T, TPk>, ISupportsWriteRepository<T, TPk>
    where T : class
    where TDbContext : DbContext
    where TPk : struct
{
    protected readonly TDbContext Context;
    protected readonly DbSet<T> Set;
    
    protected RepositoryBase(TDbContext context)
    {
        Context = context;
        Set = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(TPk id)
    {
        return await Set.FindAsync(id);
    }

    public async Task<IReadOnlyCollection<T>> GetAllAsync()
    {
        return await Set.AsNoTracking().ToListAsync();
    }

    public IQueryable<T> GetAllQueryable()
    {
        return Set.AsNoTracking();
    }

    public async Task<T> AddAsync(T entity)
    {
        var entry = await Set.AddAsync(entity);
        return entry.Entity;
    }

    public void Update(T entity)
    {
        Set.Update(entity);
    }

    public async Task DeleteAsync(TPk id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null)
            return;
        
        Set.Remove(entity);
    }
}