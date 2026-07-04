using LadyDriver.Auth.Domain.Entities;

namespace LadyDriver.Auth.Application.Interfaces;

public interface IPassengerRepository
{
    Task AddAsync(Passenger passenger);
}
