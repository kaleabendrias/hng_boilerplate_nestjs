using EmployeeService.Application.Departments.Dtos;
using MediatR;

namespace EmployeeService.Application.Departments.Commands;

public record UpdateDepartmentCommand(string Name) : IRequest<DepartmentDto?>;

public record UpdateDepartmentCommandWithId(Guid Id, string Name) : IRequest<DepartmentDto?>;

