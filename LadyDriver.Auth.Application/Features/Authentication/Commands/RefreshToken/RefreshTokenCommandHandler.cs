using LadyDriver.Auth.Application.Features.Authentication.Models;
using LadyDriver.Auth.Application.Interfaces;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.RefreshToken;

public class RefreshTokenCommandHandler
    : IRequestHandler<RefreshTokenCommand, LoginResponse?>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IJwtService _jwtService;

    public RefreshTokenCommandHandler(
        IAccountRepository accountRepository,
        IJwtService jwtService)
    {
        _accountRepository = accountRepository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> Handle(
        RefreshTokenCommand request,
        CancellationToken cancellationToken)
    {
        // Find account by refresh token
        var account = await _accountRepository
            .GetByRefreshTokenAsync(request.RefreshToken);

        if (account is null)
            return null;

        // Check token expiry
        if (account.RefreshTokenExpiry is null ||
            account.RefreshTokenExpiry < DateTime.UtcNow)
        {
            return null;
        }

        // Generate new tokens
        var accessToken = _jwtService.GenerateAccessToken(account);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Save new refresh token
        account.SetRefreshToken(
            refreshToken,
            DateTime.UtcNow.AddDays(7));

        await _accountRepository.UpdateAsync(account);
        await _accountRepository.SaveChangesAsync();

        return new LoginResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken
        };
    }
}