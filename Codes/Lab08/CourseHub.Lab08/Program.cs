using Microsoft.EntityFrameworkCore;
using CourseHub.Lab08.Data;

// Lab 8: Separate project with CourseHub_Lab08 database
// Migrations: InitialCreate (schema), SeedData (3 Roles, 4 Users, 2 Courses)
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

app.Run();
