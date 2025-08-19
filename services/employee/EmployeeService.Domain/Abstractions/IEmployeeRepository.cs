using EmployeeService.Domain.Entities;

namespace EmployeeService.Domain.Abstractions;

public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<Employee?> GetByEmailAsync(string email, CancellationToken ct);
    Task<List<Employee>> ListAsync(CancellationToken ct);
    Task AddAsync(Employee employee, CancellationToken ct);
    Task SaveChangesAsync(CancellationToken ct);
}