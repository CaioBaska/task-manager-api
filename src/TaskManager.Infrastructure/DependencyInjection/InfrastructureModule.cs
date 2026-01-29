using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Interfaces;
using TaskManager.Infrastructure.Persistence.InMemory;
using TaskManager.Infrastructure.Storage;
using TaskManager.Application.Interfaces;

namespace TaskManager.Infrastructure.DependencyInjection;

public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<ITaskRepository, TaskRepositoryInMemory>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        return services;
    }
}
