using LadyDriver.Auth.Domain.Entities;

namespace LadyDriver.Auth.Application.Interfaces;

public interface IEmployeeRepository
{
    Task AddAsync(Employee employee);
}