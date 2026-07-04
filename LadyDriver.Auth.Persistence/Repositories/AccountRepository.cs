using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Domain.Entities;
using LadyDriver.Auth.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace LadyDriver.Auth.Persistence.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly ApplicationDbContext _context;

    public AccountRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Account?> GetByIdAsync(Guid id)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Account?> GetByPhoneAsync(string phoneNumber)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
    }

    public async Task<Account?> GetByEmailAsync(string email)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task<Account?> GetByRefreshTokenAsync(string refreshToken)
    {
        return await _context.Accounts
            .FirstOrDefaultAsync(x =>
                x.RefreshToken == refreshToken);
    }

    public async Task AddAsync(Account account)
    {
        await _context.Accounts.AddAsync(account);
    }

    public Task UpdateAsync(Account account)
    {
        _context.Accounts.Update(account);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}