using LadyDriver.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LadyDriver.Auth.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Passenger> Passengers => Set<Passenger>();

    public DbSet<Driver> Drivers => Set<Driver>();

    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Otp> Otps => Set<Otp>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
