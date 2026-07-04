using LadyDriver.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LadyDriver.Auth.Persistence.Configurations;

public class DriverConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.ToTable("Drivers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.NationalId)
               .HasMaxLength(14)
               .IsRequired();

        builder.HasIndex(x => x.NationalId)
               .IsUnique();

        builder.HasOne(x => x.Account)
               .WithOne(x => x.Driver)
               .HasForeignKey<Driver>(x => x.AccountId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
