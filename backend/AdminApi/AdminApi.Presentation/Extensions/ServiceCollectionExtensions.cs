using AdminApi.Application.Interfaces;
using AdminApi.Application.Services;
using AdminApi.Domain.Repositories;
using AdminApi.Application.Mappings;
using AdminApi.Infrastructure.Data;
using AdminApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace AdminApi.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAdminApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Repositories
        services.AddScoped<IAdminRepository, AdminRepository>();
        services.AddScoped<INewsRepository, NewsRepository>();

        // Main Service (the one you have)
        services.AddScoped<IAdminApiService, AdminApiService>();

        // AutoMapper
        services.AddAutoMapper(typeof(AdminApiMappingProfile));

        return services;
    }
}