using LadyDriver.Auth.Domain.Entities;

namespace LadyDriver.Auth.Application.Interfaces;

public interface IOtpRepository
{
    Task AddAsync(Otp otp);

    Task<Otp?> GetLatestByPhoneAsync(string phoneNumber);

    Task SaveChangesAsync();
}
