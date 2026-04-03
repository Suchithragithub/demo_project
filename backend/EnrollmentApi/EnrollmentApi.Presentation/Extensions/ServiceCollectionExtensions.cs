using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Application.Mappings;
using EnrollmentApi.Application.Services;
using EnrollmentApi.Application.Validators;
using EnrollmentApi.Domain.Interfaces;
using EnrollmentApi.Infrastructure.Data;
using EnrollmentApi.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace EnrollmentApi.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring EnrollmentApi services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all EnrollmentApi services, repositories, database context, AutoMapper, and FluentValidation.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddEnrollmentApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext with MySQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Register Repositories
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ICourseEnrollRepository, CourseEnrollRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ILevelRepository, LevelRepository>();
        services.AddScoped<ISemesterRepository, SemesterRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();

        // Register Services
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ICourseEnrollService, CourseEnrollService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ILevelService, LevelService>();
        services.AddScoped<ISemesterService, SemesterService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IStudentService, StudentService>();

        // Register AutoMapper
        services.AddAutoMapper(typeof(EnrollmentApiMappingProfile));

        // Register FluentValidation
        services.AddValidatorsFromAssemblyContaining<EnrollmentApiRequestDtoValidator>();

        return services;
    }
}
