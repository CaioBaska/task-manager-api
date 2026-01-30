using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.UseCases.CreateTask;
using TaskManager.Application.UseCases.GetTask;

namespace TaskManager.Infrastructure.DependencyInjection;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreateTaskHandler>();
        services.AddScoped<GetTaskHandler>();
        services.AddScoped<CompleteTaskHandler>();

        return services;
    }
}
