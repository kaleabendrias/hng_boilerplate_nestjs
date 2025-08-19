using EmployeeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Infrastructure.Persistence;

public class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Employee>();
        e.ToTable("employees");
        e.HasKey(x => x.Id);
        e.Property(x => x.FirstName).IsRequired();
        e.Property(x => x.LastName).IsRequired();
        e.Property(x => x.Email).IsRequired();
        e.HasIndex(x => x.Email).IsUnique();
        e.Property(x => x.PasswordHash).IsRequired();
        e.Property(x => x.Role).HasDefaultValue("employee").IsRequired();
    }
}
