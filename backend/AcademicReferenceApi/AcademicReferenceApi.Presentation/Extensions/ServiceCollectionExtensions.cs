using AcademicReferenceApi.Application.Interfaces;
using AcademicReferenceApi.Application.Mappings;
using AcademicReferenceApi.Application.Services;
using AcademicReferenceApi.Infrastructure.Data;
using AcademicReferenceApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;
using AcademicReferenceApi.Domain.Repositories;

namespace AcademicReferenceApi.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddAcademicReferenceApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Repositories (only the ones that actually exist in this microservice)
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ILevelRepository, LevelRepository>();
        services.AddScoped<ISemesterRepository, SemesterRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<ICourseEnrollRepository, CourseEnrollRepository>();

        // Service
        services.AddScoped<IAcademicReferenceApiService, AcademicReferenceApiService>();

        // AutoMapper
        services.AddAutoMapper(typeof(AcademicReferenceApiMappingProfile));

        // FluentValidation - none defined yet (the validator class only exists in README)
        // services.AddValidatorsFromAssemblyContaining<AcademicReferenceApiRequestDtoValidator>();

        return services;
    }
}