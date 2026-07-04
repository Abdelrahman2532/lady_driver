using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Domain.Entities;
using LadyDriver.Auth.Persistence.Context;

namespace LadyDriver.Auth.Persistence.Repositories;

public class DriverRepository : IDriverRepository
{
    private readonly ApplicationDbContext _context;

    public DriverRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Driver driver)
    {
        await _context.Drivers.AddAsync(driver);
    }
}