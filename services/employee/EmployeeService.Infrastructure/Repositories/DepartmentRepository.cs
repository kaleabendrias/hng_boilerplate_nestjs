using EmployeeService.Domain.Abstractions;
using EmployeeService.Domain.Entities;
using EmployeeService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Infrastructure.Repositories;
public class DepartmentRepository(EmployeeDbContext context) : IDepartmentRepository
{
    private readonly EmployeeDbContext _context = context;

    public async Task<Department?> GetByIdAsync(Guid id) =>
        await _context.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d => d.Id == id);

    public async Task<IEnumerable<Department>> GetAllAsync() =>
        await _context.Departments.Include(d => d.Employees).ToListAsync();

    public async Task AddAsync(Department department)
    {
        _context.Departments.Add(department);
        await _context.SaveChangesAsync();
    }


    public async Task UpdateAsync(Department department)
    {
        _context.Departments.Update(department);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var dept = await _context.Departments.FindAsync(id);
        if (dept is not null)
        {
            _context.Departments.Remove(dept);
            await _context.SaveChangesAsync();
        }
    }


}