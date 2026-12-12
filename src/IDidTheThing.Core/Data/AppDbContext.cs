namespace IDidTheThing.Core.Data;

using Converters;
using Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
  public DbSet<Entry> Entries { get; set; } = null!;
  public DbSet<Keyword> Keywords { get; set; } = null!;
  public DbSet<Rep> Reps { get; set; } = null!;

  protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
  {
    configurationBuilder.Properties<DateTime>()
      .HaveConversion<UtcDateTimeConverter>();
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    base.OnModelCreating(modelBuilder);
  }
}
