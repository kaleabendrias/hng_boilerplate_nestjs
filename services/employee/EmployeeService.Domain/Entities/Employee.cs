namespace EmployeeService.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string FirstName { get; private set; } = default!;

    public string LastName { get; private set; } = default!;

    public string Email { get; private set; } = default!;

    public string PasswordHash { get; private set; } = default!;

    public string Role { get; private set; } = "employee"!;

    // Department relationship
    public Guid? DepartmentId { get; set; }
    public Department? Department { get; set; }


    public Guid? PositionId { get; set; }
    public Position? Position { get; set; }


    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();


    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();



    private Employee() { }

    public static Employee Create(string first, string last, string email, string passwordHash, string role = "employee")
    {
        return new Employee
        {
            FirstName = first.Trim(),
            LastName = last.Trim(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = role
        };
    }

    public void UpdateDetails(string? firstName, string? lastName, string? email, string? role)
    {
        if (!string.IsNullOrWhiteSpace(firstName))
            FirstName = firstName.Trim();

        if (!string.IsNullOrWhiteSpace(lastName))
            LastName = lastName.Trim();

        if (!string.IsNullOrWhiteSpace(email))
            Email = email.Trim().ToLowerInvariant();

        if (!string.IsNullOrWhiteSpace(role))
            Role = role;
    }

}