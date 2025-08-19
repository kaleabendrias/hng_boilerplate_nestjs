using System.Reflection;
using AutoMapper;
using EmployeeService.Application.Employees.Mappings;
using EmployeeService.Application.Employees.Validators;
using EmployeeService.Domain.Abstractions;
using EmployeeService.Infrastructure.Persistence;
using EmployeeService.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers().AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "EmployeeService", Version = "v1" });
});


// EF Core
builder.Services.AddDbContext<EmployeeDbContext>(opt =>
    opt.UseNpgsql(builder.Configuration.GetConnectionString("Default")));

// Repositories
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// AutoMapper
builder.Services.AddAutoMapper(cfg => cfg.AddProfile<EmployeeMappingProfile>());

// FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(Assembly.GetAssembly(typeof(EmployeeCreateValidator))!);

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.Run("http://localhost:5002");
