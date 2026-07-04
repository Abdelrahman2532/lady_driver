using LadyDriver.Auth.Domain.Entities;

namespace LadyDriver.Auth.Application.Interfaces;

public interface IDriverRepository
{
    Task AddAsync(Driver driver);
}