using EMSI.AirMan.Infrastructure.DAO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EMSI.AirMan.Infrastructure.Databaase.Passengers;

public class PassengerConfig : IEntityTypeConfiguration<PassengerDao>
{
    public void Configure(EntityTypeBuilder<PassengerDao> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.FullName).HasMaxLength(30);
        builder.Property(x => x.Email).HasMaxLength(30);
        builder.Property(x => x.PhoneNumber).HasMaxLength(20);
        builder.Property(x => x.PassportNumber).HasMaxLength(15).IsRequired(false);
    }
}