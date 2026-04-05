using EnrollmentApi.Application.Interfaces;
using EnrollmentApi.Application.Mappings;
using EnrollmentApi.Application.Services;
using EnrollmentApi.Infrastructure.Data;
using EnrollmentApi.Domain.Repositories;
using EnrollmentApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace EnrollmentApi.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddEnrollmentApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("DefaultConnection"))));

        // Repositories (only the ones that actually exist in Infrastructure)
        services.AddScoped<ICourseRepository, CourseRepository>();
        services.AddScoped<ICourseEnrollRepository, CourseEnrollRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();
        services.AddScoped<ILevelRepository, LevelRepository>();
        services.AddScoped<ISemesterRepository, SemesterRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();

        // Main Service (the only one you have)
        services.AddScoped<IEnrollmentApiService, EnrollmentApiService>();

        // AutoMapper
        services.AddAutoMapper(typeof(EnrollmentApiMappingProfile));

        // FluentValidation - commented out because validator class doesn't exist
        // services.AddValidatorsFromAssemblyContaining<EnrollmentApiRequestDtoValidator>();

        return services;
    }
}