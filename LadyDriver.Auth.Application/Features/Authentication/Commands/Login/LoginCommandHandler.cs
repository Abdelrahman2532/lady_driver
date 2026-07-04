using LadyDriver.Auth.Application.Features.Authentication.Models;
using LadyDriver.Auth.Application.Interfaces;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse?>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;

    public LoginCommandHandler(
        IAccountRepository accountRepository,
        IPasswordHasher passwordHasher,
        IJwtService jwtService)
    {
        _accountRepository = accountRepository;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse?> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        // Check account
        var account = await _accountRepository.GetByPhoneAsync(request.PhoneNumber);

        if (account is null)
            return null;

        // Verify password
        var isValid = _passwordHasher.Verify(
            request.Password,
            account.PasswordHash!);

        if (!isValid)
            return null;

        // Generate Tokens
        var accessToken = _jwtService.GenerateAccessToken(account);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Save Refresh Token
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