using EmployeeService.Application.Departments.Dtos;
using MediatR;

namespace EmployeeService.Application.Departments.Queries;

public record GetAllDepartmentsQuery : IRequest<IEnumerable<DepartmentDto>>;
