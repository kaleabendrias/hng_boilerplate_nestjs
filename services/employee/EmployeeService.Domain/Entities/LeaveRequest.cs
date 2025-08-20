namespace EmployeeService.Domain.Entities
{
    public class LeaveRequest
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

        // Relationship: One employee → many leave requests
        public Guid EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
