using System.Security.Claims;
using System.Text;
using EnrollmentApi.Application;
// using EnrollmentApi.Infrastructure.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using EnrollmentApi.Presentation.Extensions;

/// <summary>
/// Entry point for the EnrollmentApi microservice.
/// Handles course enrollment operations, enrollment history, and availability checking.
/// Part of the Course Enrollment Management System.
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddEnrollmentApiServices(builder.Configuration);

// Add Controllers
builder.Services.AddControllers();

// Configure JWT Authentication with Role-Based Authorization
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]!)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            RoleClaimType = ClaimTypes.Role // Ensure roles are read from the correct claim
        };
    });

builder.Services.AddAuthorization();

// Configure Swagger/OpenAPI with JWT Bearer support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "EnrollmentApi",
        Version = "v1",
        Description = "Course Enrollment Management API - Handles student course enrollments, enrollment history, and seat availability checking"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendAndGateway", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",  // Angular frontend
                "http://localhost:5000")  // API Gateway
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
// app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "EnrollmentApi v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontendAndGateway");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();