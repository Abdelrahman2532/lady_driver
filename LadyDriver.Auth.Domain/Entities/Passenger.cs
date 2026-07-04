using LadyDriver.Auth.Domain.Common;

namespace LadyDriver.Auth.Domain.Entities;

public class Passenger : BaseEntity
{
    public Guid AccountId { get; private set; }

    public Account Account { get; private set; } = default!;

    private Passenger()
    {
    }

    public Passenger(Guid accountId)
    {
        Id = Guid.NewGuid();
        AccountId = accountId;
        CreatedAt = DateTime.UtcNow;
    }
}
