using EmployeeService.Application.Departments.Dtos;
using MediatR;

namespace EmployeeService.Application.Departments.Queries;

public record GetDepartmentByIdQuery(Guid Id) : IRequest<DepartmentDto?>;
