namespace EmployeeService.Domain.Entities;

public class Department
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;


    // Relationship: One department → many employees
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();

}