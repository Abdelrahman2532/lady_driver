using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Domain.Entities;
using LadyDriver.Auth.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LadyDriver.Auth.Persistence.Repositories;

public class OtpRepository : IOtpRepository
{
    private readonly ApplicationDbContext _context;

    public OtpRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Otp otp)
    {
        await _context.Otps.AddAsync(otp);
    }

    public async Task<Otp?> GetLatestByPhoneAsync(string phoneNumber)
    {
        return await _context.Otps
            .Where(x => x.PhoneNumber == phoneNumber)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}