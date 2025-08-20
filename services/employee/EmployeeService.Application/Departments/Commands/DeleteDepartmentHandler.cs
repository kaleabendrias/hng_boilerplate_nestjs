using EmployeeService.Domain.Abstractions;
using MediatR;

namespace EmployeeService.Application.Departments.Commands;

public class DeleteDepartmentHandler : IRequestHandler<DeleteDepartmentCommand, bool>
{
    private readonly IDepartmentRepository _repository;

    public DeleteDepartmentHandler(IDepartmentRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
    {
        var department = await _repository.GetByIdAsync(request.Id);
        if (department is null) return false;

        await _repository.DeleteAsync(request.Id);
        return true;
    }
}
