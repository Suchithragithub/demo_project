using CourseManagementApi.Application.Interfaces;
using CourseManagementApi.Application.Mappings;
using CourseManagementApi.Application.Services;
using CourseManagementApi.Application.Validators;
using CourseManagementApi.Domain.Repositories;
using CourseManagementApi.Infrastructure.Data;
using CourseManagementApi.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace CourseManagementApi.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring CourseManagementApi services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all CourseManagementApi services, repositories, database context, AutoMapper, and FluentValidation.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddCourseManagementApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext with MySQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Register repositories
        services.AddScoped<ICourseRepository, CourseRepository>();

        // Register services
        services.AddScoped<ICourseManagementApiService, CourseManagementApiService>();

        // Register AutoMapper
        services.AddAutoMapper(typeof(CourseManagementApiMappingProfile));

        // Register FluentValidation validators
        // services.AddValidatorsFromAssemblyContaining<CourseManagementApiRequestDtoValidator>();

        return services;
    }
}
