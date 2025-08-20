using AutoMapper;
using EmployeeService.Application.Departments.Dtos;
using EmployeeService.Domain.Abstractions;
using MediatR;

namespace EmployeeService.Application.Departments.Queries;

public class GetDepartmentByIdHandler : IRequestHandler<GetDepartmentByIdQuery, DepartmentDto?>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;

    public GetDepartmentByIdHandler(IDepartmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DepartmentDto?> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(request.Id);
        return department is null ? null : _mapper.Map<DepartmentDto>(department);
    }
}
