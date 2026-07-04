using LadyDriver.Auth.Application.Interfaces;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.Logout;

public class LogoutCommandHandler : IRequestHandler<LogoutCommand, bool>
{
    private readonly IAccountRepository _accountRepository;

    public LogoutCommandHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<bool> Handle(
        LogoutCommand request,
        CancellationToken cancellationToken)
    {
        var account = await _accountRepository
            .GetByRefreshTokenAsync(request.RefreshToken);

        if (account is null)
            return false;

        account.RevokeRefreshToken();

        await _accountRepository.UpdateAsync(account);
        await _accountRepository.SaveChangesAsync();

        return true;
    }
}
