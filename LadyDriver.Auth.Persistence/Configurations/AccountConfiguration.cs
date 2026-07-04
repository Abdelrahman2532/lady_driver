using LadyDriver.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LadyDriver.Auth.Persistence.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PhoneNumber)
               .HasMaxLength(20)
               .IsRequired();

        builder.Property(x => x.Email)
               .HasMaxLength(200);

        builder.Property(x => x.PasswordHash)
               .HasMaxLength(500);

        builder.Property(x => x.RefreshToken)
               .HasMaxLength(500);

        builder.Property(x => x.Status)
               .HasConversion<int>();

        builder.HasIndex(x => x.PhoneNumber)
               .IsUnique();

        builder.HasIndex(x => x.Email)
               .IsUnique();

        builder.HasOne(x => x.Driver)
       .WithOne(x => x.Account)
       .HasForeignKey<Driver>(x => x.AccountId)
       .OnDelete(DeleteBehavior.Cascade);
    }
}