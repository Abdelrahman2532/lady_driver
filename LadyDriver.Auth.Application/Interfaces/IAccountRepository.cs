using LadyDriver.Auth.Domain.Entities;

namespace LadyDriver.Auth.Application.Interfaces;

public interface IAccountRepository
{
    Task<Account?> GetByIdAsync(Guid id);

    Task<Account?> GetByPhoneAsync(string phoneNumber);

    Task<Account?> GetByEmailAsync(string email);

    Task<Account?> GetByRefreshTokenAsync(string refreshToken);

    Task AddAsync(Account account);

    Task UpdateAsync(Account account);

    Task SaveChangesAsync();
}