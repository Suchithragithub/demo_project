using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentManagementApi.Application.Mappings;
using StudentManagementApi.Application.Services;
using StudentManagementApi.Application.Interfaces;
using StudentManagementApi.Application.Validators;
using StudentManagementApi.Domain.Repositories;
using StudentManagementApi.Infrastructure.Data;
using StudentManagementApi.Infrastructure.Repositories;

namespace StudentManagementApi.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring StudentManagementApi services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all StudentManagementApi services, repositories, and infrastructure components.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddStudentManagementApiServices(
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
        services.AddScoped<IUserLogRepository, UserLogRepository>();

        // Register Services
        // services.AddScoped<ICourseService, CourseService>();
        // services.AddScoped<ICourseEnrollService, CourseEnrollService>();
        // services.AddScoped<IDepartmentService, DepartmentService>();
        // services.AddScoped<ILevelService, LevelService>();
        // services.AddScoped<ISemesterService, SemesterService>();
        // services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IStudentManagementApiService, StudentManagementApiService>();
        // services.AddScoped<IUserLogService, UserLogService>();

        // Register AutoMapper
        services.AddAutoMapper(typeof(StudentManagementApiMappingProfile));

        // Register FluentValidation
        // services.AddValidatorsFromAssemblyContaining<StudentManagementApiRequestDtoValidator>();

        return services;
    }
}
