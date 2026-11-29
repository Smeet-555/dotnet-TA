using Microsoft.EntityFrameworkCore;
using CourseHub.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseSqlServer(connectionString));

var app = builder.Build();

app.Run();
