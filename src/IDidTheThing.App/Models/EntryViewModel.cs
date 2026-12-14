namespace IDidTheThing.App.Models;

using System.Diagnostics.CodeAnalysis;
using Core.Data.Entities;
using Core.Enums;

public sealed record class EntryViewModel
{
  public static EntryViewModel From(Entry entry) => new()
  {
    Id = entry.Id,
    Inbox = entry.Inbox,
    Keywords = entry.Keywords.Select(k => k.Value).ToList(),
    LoggedAt = DateTime.SpecifyKind(entry.LoggedAt, DateTimeKind.Utc).ToLocalTime(),
    MessageType = entry.IsTask ? null : entry.MessageType,
    RepId = entry.RepId,
    RepName = entry.Rep.Name,
    SaleOrderNumber = entry.SaleOrderNumber,
    TaskType = entry.IsTask ? entry.TaskType : null
  };

  public required int Id { get; init; }
  public required Inbox Inbox { get; init; }
  public List<string> Keywords { get; init; } = [];
  public required DateTime LoggedAt { get; init; }
  public MessageType? MessageType { get; set; }
  public required int RepId { get; init; }
  public required string RepName { get; init; }
  public string? SaleOrderNumber { get; init; }
  public TaskType? TaskType { get; init; }

  [MemberNotNullWhen(true, nameof(TaskType)), MemberNotNullWhen(false, nameof(MessageType))]
  public bool IsTask => TaskType is not null;
}
