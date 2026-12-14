namespace IDidTheThing.Core.Data.Entities;

using Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

[EntityTypeConfiguration(typeof(EntryConfig))]
[Index(nameof(LoggedAt))]
[Index(nameof(RepId), nameof(LoggedAt), IsDescending = new[] { false, true })]
[Index(nameof(SaleOrderNumber))]
public sealed class Entry
{
  public int Id { get; set; }
  public Inbox Inbox { get; set; }
  public DateTime LoggedAt { get; set; } = DateTime.UtcNow;
  public MessageType? MessageType { get; set; }
  public int RepId { get; set; }
  public string? SaleOrderNumber { get; set; }
  public TaskType? TaskType { get; set; }

  public List<Keyword> Keywords { get; set; } = [];
  public Rep Rep { get; set; } = null!;

  public bool IsTask => TaskType is not null;
}

public sealed class EntryConfig : IEntityTypeConfiguration<Entry>
{
  public void Configure(EntityTypeBuilder<Entry> builder)
  {
    builder.ToTable(t => t.HasCheckConstraint(
      "CK_Entries_TaskOrMessage",
      "(\"TaskType\" IS NULL) <> (\"MessageType\" IS NULL)"
    ));

    builder.Property(e => e.Inbox)
      .HasConversion<string>();
    builder.Property(e => e.MessageType)
      .HasConversion<string>();
    builder.Property(e => e.TaskType)
      .HasConversion<string>();

    builder.HasOne(e => e.Rep)
      .WithMany(r => r.Entries)
      .HasForeignKey(e => e.RepId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasMany(e => e.Keywords)
      .WithMany()
      .UsingEntity("EntryKeywords");
  }
}
