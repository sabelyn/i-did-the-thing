using IDidTheThing.Core.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace IDidTheThing.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddIDidTheThingCore(this IServiceCollection services, string databasePath)
    {
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Data Source={databasePath}"));

        return services;
    }
}
