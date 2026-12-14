namespace IDidTheThing.Core;

using Contracts;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Repositories;


public static class ServiceCollectionExtensions
{
  public static IServiceCollection AddIDidTheThingCore(this IServiceCollection services, string databasePath)
  {
    services.AddDbContextFactory<AppDbContext>(options =>
        options.UseSqlite($"Data Source={databasePath}"));
    services.AddSingleton<IEntryRepository, EntryRepository>()
      .AddSingleton<IKeywordRepository, KeywordRepository>()
      .AddSingleton<IRepRepository, RepRepository>();

    return services;
  }
}
