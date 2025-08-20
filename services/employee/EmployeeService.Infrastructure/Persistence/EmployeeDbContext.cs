using EmployeeService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeService.Infrastructure.Persistence;

public class EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();

    public DbSet<Department> Departments { get; set; }

    public DbSet<Position> Positions { get; set; }

    public DbSet<Attendance> Attendances { get; set; }


    public DbSet<LeaveRequest> LeaveRequests { get; set; }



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


        // ================= DEPARTMENT =================
    var d = modelBuilder.Entity<Department>();
    d.ToTable("departments");
    d.HasKey(x => x.Id);
    d.Property(x => x.Name).IsRequired();

    // One Department → many Employees
    d.HasMany(dep => dep.Employees)
     .WithOne(emp => emp.Department)
     .HasForeignKey(emp => emp.DepartmentId)
     .OnDelete(DeleteBehavior.Restrict);

    // ================= POSITION =================
    var p = modelBuilder.Entity<Position>();
    p.ToTable("positions");
    p.HasKey(x => x.Id);
    p.Property(x => x.Title).IsRequired();

    // One Position → many Employees
    p.HasMany(pos => pos.Employees)
     .WithOne(emp => emp.Position)
     .HasForeignKey(emp => emp.PositionId)
     .OnDelete(DeleteBehavior.Restrict);

    // ================= ATTENDANCE =================
    var a = modelBuilder.Entity<Attendance>();
    a.ToTable("attendances");
    a.HasKey(x => x.Id);
    a.Property(x => x.CheckIn).IsRequired();

    // One Employee → many Attendances
    a.HasOne(att => att.Employee)
     .WithMany(emp => emp.Attendances)
     .HasForeignKey(att => att.EmployeeId)
     .OnDelete(DeleteBehavior.Cascade);

    // ================= LEAVE REQUEST =================
    var l = modelBuilder.Entity<LeaveRequest>();
    l.ToTable("leave_requests");
    l.HasKey(x => x.Id);
    l.Property(x => x.StartDate).IsRequired();
    l.Property(x => x.EndDate).IsRequired();
    l.Property(x => x.Status).HasDefaultValue("Pending");

    // One Employee → many LeaveRequests
    l.HasOne(lr => lr.Employee)
     .WithMany(emp => emp.LeaveRequests)
     .HasForeignKey(lr => lr.EmployeeId)
     .OnDelete(DeleteBehavior.Cascade);

    base.OnModelCreating(modelBuilder);
    }
}
