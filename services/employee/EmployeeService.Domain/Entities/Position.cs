namespace EmployeeService.Domain.Entities
{
    public class Position
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;

        // Relationship: One position → many employees
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
