using AutoMapper;
using EmployeeService.Application.Employees.Dtos;
using EmployeeService.Domain.Entities;

namespace EmployeeService.Application.Employees.Mappings;

public class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<Employee, EmployeeResponse>();
    }
}
