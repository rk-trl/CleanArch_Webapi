using CleanArch_WebAPI.Application.Interfaces;
using CleanArch_WebAPI.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CleanArch_WebAPI.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
