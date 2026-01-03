using EMSI.AirMan.Infrastructure.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace EMSI.AirMan.Infrastructure.Databaase;

public class UnitOfWork : DbContext, IUnitOfWork
{
    public UnitOfWork(DbContextOptions<UnitOfWork> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UnitOfWork).Assembly);
    }
    
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseNpgsql().UseSnakeCaseNamingConvention();

    public async Task<int> CommitAsync()
    {
        try
        {
            return await SaveChangesAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return 0;
        }
    }
}