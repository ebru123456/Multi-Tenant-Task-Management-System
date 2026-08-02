using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MultiTenantTaskManagement.Application.Services;

namespace MultiTenantTaskManagement.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();

        return services;
    }
}
