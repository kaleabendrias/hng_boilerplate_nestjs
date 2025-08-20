using AutoMapper;
using EmployeeService.Application.Departments.Dtos;
using EmployeeService.Domain.Entities;

namespace EmployeeService.Application.Departments.Mappings;

public class DepartmentMappingProfile : Profile
{
    public DepartmentMappingProfile()
    {
        CreateMap<Department, DepartmentDto>().ReverseMap();
    }
}
