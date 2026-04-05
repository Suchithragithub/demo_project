using CourseManagementApi.Application;
using CourseManagementApi.Infrastructure;
using CourseManagementApi.Presentation.Middleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

/// <summary>
/// Entry point for the CourseManagementApi microservice.
/// This service manages the course catalog including course creation, updates, and seat availability.
/// Part of the Course Enrollment Management System.
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
// builder.Services.AddCourseManagementApiServices(builder.Configuration);

// Add controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI with JWT Bearer support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Course Management API",
        Version = "v1",
        Description = "API for managing course catalog, course details, and seat availability in the Course Enrollment Management System"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below.",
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
                },
                Scheme = "oauth2",
                Name = "Bearer",
                In = ParameterLocation.Header
            },
            new List<string>()
        }
    });
});

// Configure JWT Authentication with role-based authorization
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
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = ClaimTypes.Role // Ensure roles are read from the correct claim
        };

        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers.Add("Token-Expired", "true");
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization();

// Configure CORS to allow Angular frontend and API Gateway
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendAndGateway", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",  // Angular frontend
                "http://localhost:5000",  // API Gateway
                "https://localhost:4200",
                "https://localhost:5000"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline

// Global exception handling middleware (must be first)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger UI (Development only)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Course Management API v1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at root
    });
}

// HTTPS Redirection
app.UseHttpsRedirection();

// CORS - must come before authentication/authorization
app.UseCors("AllowFrontendAndGateway");

// Authentication - MUST come before Authorization
app.UseAuthentication();

// Authorization
app.UseAuthorization();

// Map controllers
app.MapControllers();

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new
{
    service = "CourseManagementApi",
    status = "healthy",
    timestamp = DateTime.UtcNow
})).AllowAnonymous();

app.Run();