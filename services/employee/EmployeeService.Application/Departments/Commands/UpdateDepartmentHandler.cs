using AutoMapper;
using EmployeeService.Application.Departments.Dtos;
using EmployeeService.Domain.Abstractions;
using MediatR;

namespace EmployeeService.Application.Departments.Commands;

public class UpdateDepartmentHandler : IRequestHandler<UpdateDepartmentCommandWithId, DepartmentDto?>
{
    private readonly IDepartmentRepository _repository;
    private readonly IMapper _mapper;

    public UpdateDepartmentHandler(IDepartmentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DepartmentDto?> Handle(UpdateDepartmentCommandWithId request, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(request.Id);
        if (department is null) return null;

        // Update only the Name
        department.Name = request.Name;
        await _repository.UpdateAsync(department);

        return _mapper.Map<DepartmentDto>(department);
    }
}
