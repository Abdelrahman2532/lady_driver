using LadyDriver.Auth.Domain.Common;

namespace LadyDriver.Auth.Domain.Entities;

public class Otp : BaseEntity
{
    public string PhoneNumber { get; private set; } = default!;

    public string Code { get; private set; } = default!;

    public DateTime ExpiryTime { get; private set; }

    public bool IsUsed { get; private set; }

    private Otp()
    {
    }

    public Otp(string phoneNumber, string code, DateTime expiryTime)
    {
        Id = Guid.NewGuid();
        PhoneNumber = phoneNumber;
        Code = code;
        ExpiryTime = expiryTime;
        IsUsed = false;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsUsed()
    {
        IsUsed = true;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsExpired()
    {
        return DateTime.UtcNow > ExpiryTime;
    }
    public bool IsValidCode(string code)
    {
        return Code == code;
    }
}