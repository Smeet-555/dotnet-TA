using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using AutoMapper;
using CourseHub.Lab23.Data;
using CourseHub.Lab23.Mappings;
using FluentValidation;
using CourseHub.Lab23.Validators;
using CourseHub.Lab23.Authorization.Handlers;
using CourseHub.Lab23.Authorization.Requirements;
using Microsoft.AspNetCore.Authorization;

// Lab 23: Policy-Based Authorization
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<CourseHubDbContext>(options =>
    options.UseSqlServer(connectionString));

builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddValidatorsFromAssemblyContaining<UserCreateDtoValidator>();
builder.Services.AddControllers();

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
