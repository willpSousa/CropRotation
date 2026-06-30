using CropRotation.Application.Mappings;
using CropRotation.Application.Services;
using CropRotation.Domain.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CropRotation.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddValidatorsFromAssembly(assembly);

        services.AddAutoMapper(cfg => cfg.AddProfile<AutoMapperProfile>());

        services.AddScoped<NetReturnCalculatorService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IFarmService, FarmService>();
        services.AddScoped<ICropService, CropService>();
        services.AddScoped<IOptimizationService, OptimizationService>();

        return services;
    }
}
