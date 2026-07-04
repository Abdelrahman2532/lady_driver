using LadyDriver.Auth.Domain.Common;
using LadyDriver.Auth.Domain.Enums;

namespace LadyDriver.Auth.Domain.Entities;

public class Account : BaseEntity
{
    public string PhoneNumber { get; private set; } = default!;

    public string? Email { get; private set; }

    public string? PasswordHash { get; private set; }

    public AccountStatus Status { get; private set; }

    public string? RefreshToken { get; private set; }

    public DateTime? RefreshTokenExpiry { get; private set; }

    public Passenger? Passenger { get; private set; }

    public Driver? Driver { get; private set; }

    public Employee? Employee { get; private set; }

    // Constructor required by Entity Framework
    private Account()
    {
    }

    public Account(
        string phoneNumber,
        string? email,
        string? passwordHash,
        AccountStatus status)
    {
        Id = Guid.NewGuid();
        PhoneNumber = phoneNumber;
        Email = email;
        PasswordHash = passwordHash;
        Status = status;
        CreatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        Status = AccountStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Suspend()
    {
        Status = AccountStatus.Suspended;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = AccountStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void SetRefreshToken(string token, DateTime expiry)
    {
        RefreshToken = token;
        RefreshTokenExpiry = expiry;
        UpdatedAt = DateTime.UtcNow;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiry = null;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangeEmail(string email)
    {
        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public void ChangePassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        UpdatedAt = DateTime.UtcNow;
    }
}