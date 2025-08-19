using EmployeeService.Application.Employees.Dtos;
using FluentValidation;

namespace EmployeeService.Application.Employees.Validators;

public class EmployeeCreateValidator : AbstractValidator<EmployeeCreateRequest>
{
    public EmployeeCreateValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.Role);
    }
}
