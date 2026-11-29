using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using AutoMapper;
using CourseHub.Lab19.Data;
using CourseHub.Lab19.Mappings;
using FluentValidation;
using CourseHub.Lab19.Validators;

// Lab 17: Routing & Route Constraints
// Migrations: InitialCreate (schema), SeedData (3 Roles, 4 Users, 2 Courses), AllowPendingSubmissionStatus
// Lab 13: Pagination, Sorting and Filtering
// Lab 14: Common Response Wrapper
// Lab 15: DTOs and AutoMapper
// Lab 16: Model Binding using Body, Query, Route, Header and Form
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddValidatorsFromAssemblyContaining<UserCreateDtoValidator>();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseStaticFiles();

app.UseCors();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapControllers();

app.MapGet("/scalar", () => Results.Redirect("/scalar/v1?openapiUrl=/openapi/v1.json"));

Console.WriteLine("===========================================");
Console.WriteLine("Scalar UI available at: http://localhost:5004/scalar");
Console.WriteLine("OpenAPI document available at: http://localhost:5004/openapi/v1.json");
Console.WriteLine("===========================================");

app.Run();
