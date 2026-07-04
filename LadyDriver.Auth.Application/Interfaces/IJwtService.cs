using LadyDriver.Auth.Domain.Entities;

namespace LadyDriver.Auth.Application.Interfaces;

public interface IJwtService
{
    string GenerateAccessToken(Account account);

    string GenerateRefreshToken();
}
