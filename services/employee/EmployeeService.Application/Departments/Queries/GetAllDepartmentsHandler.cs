using AutoMapper;
using EmployeeService.Application.Departments.Dtos;
using EmployeeService.Domain.Abstractions;
using MediatR;

namespace EmployeeService.Application.Departments.Queries;

public class GetAllDepartmentsHandler : IRequestHandler<GetAllDepartmentsQuery, IEnumerable<DepartmentDto>>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;

    public GetAllDepartmentsHandler(IDepartmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DepartmentDto>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var departments = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<DepartmentDto>>(departments);
    }
}
