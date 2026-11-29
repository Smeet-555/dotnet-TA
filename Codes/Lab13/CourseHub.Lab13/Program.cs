using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using CourseHub.Lab13.Data;

// Lab 13: Separate project with CourseHub_Lab13 database
// Migrations: InitialCreate (schema), SeedData (3 Roles, 4 Users, 2 Courses), AllowPendingSubmissionStatus
// Lab 13: Pagination, Sorting and Filtering
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseSqlServer(connectionString));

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

app.UseCors();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapControllers();

app.MapGet("/scalar", () => Results.Redirect("/scalar/v1?openapiUrl=/openapi/v1.json"));

Console.WriteLine("===========================================");
Console.WriteLine("Scalar UI available at: http://localhost:5002/scalar");
Console.WriteLine("OpenAPI document available at: http://localhost:5002/openapi/v1.json");
Console.WriteLine("===========================================");

app.Run();
