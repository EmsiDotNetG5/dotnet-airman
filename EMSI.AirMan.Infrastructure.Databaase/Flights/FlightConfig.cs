using EMSI.AirMan.Infrastructure.DAO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMSI.AirMan.Infrastructure.Databaase.Flights;

public class FlightConfig : IEntityTypeConfiguration<FlightDao>
{
    public void Configure(EntityTypeBuilder<FlightDao> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.DepartureFrom).HasMaxLength(30);
        builder.Property(x => x.ArrivalTo).HasMaxLength(30);
    }
}