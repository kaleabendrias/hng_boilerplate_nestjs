namespace EmployeeService.Domain.Entities
{
    public class Attendance
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CheckIn { get; set; }
        public DateTime? CheckOut { get; set; }

        // Relationship: One employee → many attendances
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
