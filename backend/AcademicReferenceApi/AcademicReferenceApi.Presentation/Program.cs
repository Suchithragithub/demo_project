using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using AcademicReferenceApi.Application;
using AcademicReferenceApi.Presentation.Middleware;
using AcademicReferenceApi.Presentation.Extensions;

/// <summary>
/// Entry point for the AcademicReferenceApi microservice.
/// Manages academic metadata including sessions, departments, levels, and semesters.
/// Part of the Course Enrollment Management System.
/// </summary>

var builder = WebApplication.CreateBuilder(args);

// Register application services
builder.Services.AddAcademicReferenceApiServices(builder.Configuration);

// Add controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI with JWT Bearer support
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Academic Reference API",
        Version = "v1",
        Description = "Manages academic metadata including sessions, departments, levels, and semesters for the Course Enrollment Management System"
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
    });

builder.Services.AddAuthorization();

// Configure CORS for Angular frontend and API Gateway
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontendAndGateway", policy =>
    {
        policy.WithOrigins(
                "http://localhost:4200",  // Angular frontend
                "http://localhost:5000",  // API Gateway
                "https://localhost:4200",
                "https://localhost:5000")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials();
    });
});

var app = builder.Build();

// Configure middleware pipeline
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Academic Reference API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowFrontendAndGateway");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();