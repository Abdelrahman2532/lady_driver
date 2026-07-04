using LadyDriver.Auth.Domain.Common;

namespace LadyDriver.Auth.Domain.Entities;

public class Driver : BaseEntity
{
    public Guid AccountId { get; private set; }

    public Account Account { get; private set; } = default!;

    public string NationalId { get; private set; } = default!;

    private Driver()
    {
    }

    public Driver(Guid accountId, string nationalId)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        NationalId = nationalId;
        CreatedAt = DateTime.UtcNow;
    }

    public void ChangeNationalId(string nationalId)
    {
        NationalId = nationalId;
        UpdatedAt = DateTime.UtcNow;
    }
}