using AutoMapper;
using EmployeeService.Application.Departments.Dtos;
using EmployeeService.Domain.Abstractions;
using EmployeeService.Domain.Entities;
using MediatR;

namespace EmployeeService.Application.Departments.Commands;

public class CreateDepartmentHandler : IRequestHandler<CreateDepartmentCommand, DepartmentDto>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;

    public CreateDepartmentHandler(IDepartmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DepartmentDto> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = new Department { Name = request.Name };
        await _repository.AddAsync(department);
        return _mapper.Map<DepartmentDto>(department);
    }
}
