namespace IDidTheThing.Core.Data.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

[EntityTypeConfiguration(typeof(RepConfig))]
[Index(nameof(Name), IsUnique = true)]
public sealed class Rep
{
  public int Id { get; set; }
  public required string Name { get; set; }
  public bool IsRemoved { get; set; }

  public List<Entry> Entries { get; set; } = [];
}

public sealed class RepConfig : IEntityTypeConfiguration<Rep>
{
  public void Configure(EntityTypeBuilder<Rep> builder)
  {
    builder.Property(r => r.Name)
      .UseCollation("NOCASE");
  }
}

