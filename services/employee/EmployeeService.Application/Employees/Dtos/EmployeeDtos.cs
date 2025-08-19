namespace EmployeeService.Application.Employees.Dtos;

public record EmployeeCreateRequest(string FirstName, string LastName, string Email, string Password, string Role = "employee");

public record EmployeeUpdateRequest(string? FirstName, string? LastName, string? Email, string? Role);

public record EmployeeResponse(Guid Id, string FirstName, string LastName, string Email, string Role);