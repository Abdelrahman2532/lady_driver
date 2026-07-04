using LadyDriver.Auth.Application.Interfaces;
using LadyDriver.Auth.Domain.Entities;
using LadyDriver.Auth.Domain.Enums;
using MediatR;

namespace LadyDriver.Auth.Application.Features.Authentication.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, bool>
{
    private readonly IAccountRepository _accountRepository;
    private readonly IDriverRepository _driverRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterCommandHandler(
        IAccountRepository accountRepository,
        IDriverRepository driverRepository,
        IPasswordHasher passwordHasher)
    {
        _accountRepository = accountRepository;
        _driverRepository = driverRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<bool> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        // Check if phone already exists
        var existingPhone =
            await _accountRepository.GetByPhoneAsync(request.PhoneNumber);

        if (existingPhone is not null)
            return false;

        // Check if email already exists
        var existingEmail =
            await _accountRepository.GetByEmailAsync(request.Email);

        if (existingEmail is not null)
            return false;

        // Hash Password
        var passwordHash =
            _passwordHasher.Hash(request.Password);

        // Create Account
        var account = new Account(
            request.PhoneNumber,
            request.Email,
            passwordHash,
            AccountStatus.Active);

        await _accountRepository.AddAsync(account);

        // Create Driver
        var driver = new Driver(
            account.Id,
            request.NationalId);

        await _driverRepository.AddAsync(driver);

        // Save
        await _accountRepository.SaveChangesAsync();

        return true;
    }
}