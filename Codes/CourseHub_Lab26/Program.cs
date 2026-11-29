using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using AutoMapper;
using CourseHub.Lab26.Data;
using CourseHub.Lab26.Mappings;
using FluentValidation;
using CourseHub.Lab26.Validators;
using CourseHub.Lab26.Authorization.Handlers;
using CourseHub.Lab26.Authorization.Requirements;
using CourseHub.Lab26.Models;
using Microsoft.AspNetCore.Authorization;
using CourseHub.Lab26.Services;
using CourseHub.Lab26.Repositories;
using Microsoft.AspNetCore.Identity;

// Lab 26: Service Layer
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddValidatorsFromAssemblyContaining<UserCreateDtoValidator>();
builder.Services.AddControllers();

// Register PasswordHasher for User entity (Lab 24)
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

// Repository Layer registrations (Lab 26)
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<ISubmissionRepository, SubmissionRepository>();
builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

// Service Layer registrations (Lab 25)
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<IAssignmentService, AssignmentService>();
builder.Services.AddScoped<ISubmissionService, SubmissionService>();

// Configure JWT Authentication
var jwtSettings = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSettings["Key"]
    ?? throw new InvalidOperationException("JWT Secret Key is not configured in appsettings.json.");
var jwtIssuer = jwtSettings["Issuer"] ?? "CourseHub";
var jwtAudience = jwtSettings["Audience"] ?? "CourseHubClient";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});

// Configure Policy-Based Authorization (Lab 23)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("CourseOwnership", policy =>
        policy.Requirements.Add(new CourseOwnershipRequirement()));
});

builder.Services.AddScoped<IAuthorizationHandler, CourseOwnershipHandler>();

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

app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapControllers();

app.MapGet("/scalar", () => Results.Redirect("/scalar/v1?openapiUrl=/openapi/v1.json"));

Console.WriteLine("===========================================");
Console.WriteLine("Scalar UI available at: http://localhost:5004/scalar");
Console.WriteLine("OpenAPI document available at: http://localhost:5004/openapi/v1.json");
Console.WriteLine("===========================================");

app.Run();
