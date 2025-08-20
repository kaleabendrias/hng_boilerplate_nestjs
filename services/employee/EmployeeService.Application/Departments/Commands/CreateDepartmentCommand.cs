using EmployeeService.Application.Departments.Dtos;
using MediatR;

namespace EmployeeService.Application.Departments.Commands;

public record CreateDepartmentCommand(string Name) : IRequest<DepartmentDto>;
