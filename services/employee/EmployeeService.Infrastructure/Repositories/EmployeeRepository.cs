using EmployeeService.Domain.Abstractions;
using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Infrastructure.Repositories;

public class EmployeeRepository(EmployeeDbContext db) : IEmployeeRepository
{
    public Task<Employee?> GetByIdAsync(Guid id, CancellationToken ct)
    => db.Employees.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<Employee?> GetByEmailAsync(string Email, CancellationToken ct)
    => db.Employees.FirstOrDefaultAsync(x => x.Email == Email, ct);

    public async Task AddAsync(Employee employee, CancellationToken ct)
    => await db.Employees.AddAsync(employee, ct);

    public async Task<List<Employee>> ListAsync(CancellationToken ct)
    => await db.Employees.AsNoTracking().ToListAsync(ct);

    public Task UpdateAsync(Employee employee, CancellationToken ct)
    {
        db.Employees.Update(employee);
        return Task.CompletedTask;
    }

    public async Task DeleteAsync(Employee employee, CancellationToken ct = default)
    {
        db.Employees.Remove(employee);
        await db.SaveChangesAsync(ct);
    }

    public Task SaveChangesAsync(CancellationToken ct)
    => db.SaveChangesAsync(ct);
}