using CropRotation.Application.Interfaces;
using CropRotation.Domain.Interfaces.Repositories;
using CropRotation.Domain.Interfaces.Services;
using CropRotation.Infrastructure.Persistence;
using CropRotation.Infrastructure.Persistence.Repositories;
using CropRotation.Infrastructure.Persistence.Seed;
using CropRotation.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CropRotation.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("MariaDb")
            ?? throw new InvalidOperationException("Connection string 'MariaDb' not configured.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseMySql(connectionString,
                ServerVersion.AutoDetect(connectionString),
                mySqlOptions => mySqlOptions.EnableRetryOnFailure(3)));

        services.AddHttpContextAccessor();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFarmRepository, FarmRepository>();
        services.AddScoped<ICropRepository, CropRepository>();
        services.AddScoped<IOptimizationRunRepository, OptimizationRunRepository>();
        services.AddScoped<ICropRotationSolver, CropRotationSolverService>();
        services.AddScoped<IExcelImportService, ExcelImportService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<DataSeeder>();

        return services;
    }
}
