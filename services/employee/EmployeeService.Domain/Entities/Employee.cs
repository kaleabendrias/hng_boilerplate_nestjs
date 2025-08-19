namespace EmployeeService.Domain.Entities;

public class Employee
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string FirstName { get; private set; } = default!;

    public string LastName { get; private set; } = default!;

    public string Email { get; private set; } = default!;

    public string PasswordHash { get; private set; } = default!;

    public string Role { get; private set; } = "employee"!;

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

}