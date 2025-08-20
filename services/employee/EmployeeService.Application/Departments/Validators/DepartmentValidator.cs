using EmployeeService.Application.Departments.Dtos;
using FluentValidation;

namespace EmployeeService.Application.Departments.Validators;

public class DepartmentValidator : AbstractValidator<DepartmentDto>
{
    public DepartmentValidator()
    {
        RuleFor(d => d.Name)
            .NotEmpty().WithMessage("Department name is required")
            .MaximumLength(100).WithMessage("Name must not exceed 100 characters");
    }
}
