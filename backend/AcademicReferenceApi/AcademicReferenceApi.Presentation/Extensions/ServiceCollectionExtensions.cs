using AcademicReferenceApi.Application.Interfaces;
// using AcademicReferenceApi.Application.Interfaces.Services;
using AcademicReferenceApi.Application.Mappings;
using AcademicReferenceApi.Application.Services;
// using AcademicReferenceApi.Application.Validators;
using AcademicReferenceApi.Infrastructure.Data;
using AcademicReferenceApi.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace AcademicReferenceApi.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring AcademicReferenceApi services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all AcademicReferenceApi services, repositories, database context, AutoMapper, and FluentValidation.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddAcademicReferenceApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext with MySQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Register Repositories
        services.AddScoped<ICourseEnrollRepository, CourseEnrollRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ILevelRepository, LevelRepository>();
        services.AddScoped<ISemesterRepository, SemesterRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();

        // Register Services
        services.AddScoped<ICourseEnrollService, CourseEnrollService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ILevelService, LevelService>();
        services.AddScoped<ISemesterService, SemesterService>();
        services.AddScoped<ISessionService, SessionService>();

        // Register AutoMapper
        services.AddAutoMapper(typeof(AcademicReferenceApiMappingProfile));

        // Register FluentValidation
        services.AddValidatorsFromAssemblyContaining<AcademicReferenceApiRequestDtoValidator>();

        return services;
    }
}