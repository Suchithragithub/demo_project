using AdminApi.Application.Interfaces;
using AdminApi.Application.Mappings;
using AdminApi.Application.Services;
using AdminApi.Application.Validators;
using AdminApi.Infrastructure.Data;
using AdminApi.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace AdminApi.Presentation.Extensions;

/// <summary>
/// Extension methods for configuring AdminApi services in the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all AdminApi services, repositories, database context, AutoMapper, and FluentValidation.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="configuration">The application configuration.</param>
    /// <returns>The service collection for method chaining.</returns>
    public static IServiceCollection AddAdminApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Register DbContext with MySQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Register repositories
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<INewsRepository, NewsRepository>();

        // Register services
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<INewsService, NewsService>();

        // Register AutoMapper
        services.AddAutoMapper(typeof(AdminApiMappingProfile));

        // Register FluentValidation validators
        services.AddValidatorsFromAssemblyContaining<AdminApiRequestDtoValidator>();

        return services;
    }
}