using LadyDriver.Auth.Domain.Common;

namespace LadyDriver.Auth.Domain.Entities;

public class Employee : BaseEntity
{
    public Guid AccountId { get; private set; }

    public Account Account { get; private set; } = default!;

    private Employee()
    {
    }

    public Employee(Guid accountId)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        CreatedAt = DateTime.UtcNow;
    }
}
