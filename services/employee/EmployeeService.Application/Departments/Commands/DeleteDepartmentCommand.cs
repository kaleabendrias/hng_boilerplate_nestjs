using MediatR;

namespace EmployeeService.Application.Departments.Commands;

public record DeleteDepartmentCommand(Guid Id) : IRequest<bool>;
