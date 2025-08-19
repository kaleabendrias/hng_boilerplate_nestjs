using AutoMapper;
using EmployeeService.Application.Employees.Dtos;
using EmployeeService.Domain.Abstractions;
using EmployeeService.Domain.Entities;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace EmployeeService.Api.Controllers;

[ApiController]
[Route("api/v1/employees")]
public class EmployeeController(
    IEmployeeRepository repo,
    IValidator<EmployeeCreateRequest> validator,
    IMapper mapper
) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> List(CancellationToken ct)
    {
        var employees = await repo.ListAsync(ct);
        return Ok(mapper.Map<List<EmployeeResponse>>(employees));
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeResponse>> Create([FromBody] EmployeeCreateRequest request, CancellationToken ct)
    {
        var validation = await validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var errors = validation.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(e => e.ErrorMessage).ToArray()
                );

            return ValidationProblem(new ValidationProblemDetails(errors));
        }

        // very simple hash for demo; replace with a strong password hasher later
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Password)));

        if (await repo.GetByEmailAsync(request.Email.ToLowerInvariant(), ct) is not null)
            return Conflict(new { message = "Email already exists" });

        var emp = Employee.Create(request.FirstName, request.LastName, request.Email, hash, request.Role);

        await repo.AddAsync(emp, ct);
        await repo.SaveChangesAsync(ct);

        var response = mapper.Map<EmployeeResponse>(emp);
        return CreatedAtAction(nameof(List), new { id = response.Id }, response);

    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<EmployeeResponse>> GetById(Guid id, CancellationToken ct)
    {
        var employee = await repo.GetByIdAsync(id, ct);
        if (employee is null)
            return NotFound(new { message = "Employee not found" });
        return Ok(mapper.Map<EmployeeResponse>(employee));
    }

    [HttpGet("email/{email}")]
    public async Task<ActionResult<EmployeeResponse>> GetByEmail(string email, CancellationToken ct)
    {
        var employee = await repo.GetByEmailAsync(email.ToLowerInvariant(), ct);
        if (employee is null)
            return NotFound(new { message = "Employee not found" });
        return Ok(mapper.Map<EmployeeResponse>(employee));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<EmployeeResponse>> Update(Guid id, [FromBody] EmployeeUpdateRequest request, CancellationToken ct)
    {
        var employee = await repo.GetByIdAsync(id, ct);
        if (employee is null)
            return NotFound(new { message = "Employee not found" });

        employee.UpdateDetails(request.FirstName, request.LastName, request.Email, request.Role);

        await repo.UpdateAsync(employee, ct);
        await repo.SaveChangesAsync(ct);

        return Ok(mapper.Map<EmployeeResponse>(employee));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var employee = await repo.GetByIdAsync(id, ct);
        if (employee is null)
            return NotFound(new { message = "Employee not found" });
        // SOFT DELETE: implement soft delete
        await repo.DeleteAsync(employee, ct);
        await repo.SaveChangesAsync(ct);
        return NoContent();
    }
}