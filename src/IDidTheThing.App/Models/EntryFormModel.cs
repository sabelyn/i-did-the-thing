namespace IDidTheThing.App.Models;

using System.ComponentModel.DataAnnotations;
using Core.Data.Entities;
using Core.Enums;
using Validation;

public sealed class EntryFormModel
{
  public static EntryFormModel From(EntryViewModel entry) => new()
  {
    Id = entry.Id,
    Inbox = entry.Inbox,
    RepId = entry.RepId,
    IsTask = entry.IsTask,
    TaskType = entry.TaskType,
    MessageType = entry.MessageType,
    SaleOrderNumber = entry.SaleOrderNumber,
    Keywords = [.. entry.Keywords],
    LoggedAt = entry.LoggedAt
  };

  public int? Id { get; init; }

  public bool IsEditing => Id is not null;

  [RequiredWhen(nameof(IsEditing), true, ErrorMessage = "Pick when you did it.")]
  public DateTime? LoggedAt { get; set; }

  [Required(ErrorMessage = "Pick an inbox.")]
  public Inbox? Inbox { get; set; }

  [Required(ErrorMessage = "Pick a rep.")]
  public int? RepId { get; set; }

  public bool IsTask { get; set; }

  [RequiredWhen(nameof(IsTask), true, ErrorMessage = "Pick a task type.")]
  public TaskType? TaskType { get; set; }

  [RequiredWhen(nameof(IsTask), false, ErrorMessage = "Pick a message type.")]
  public MessageType? MessageType { get; set; }

  [RegularExpression("^[0-9]*$", ErrorMessage = "Sale order # can only contain digits.")]
  public string? SaleOrderNumber { get; set; }

  public List<string> Keywords { get; set; } = [];

  public Entry ToEntity()
  {
    if (Inbox is null)
    {
      throw new InvalidOperationException($"{nameof(Inbox)} is required.");
    }

    if (RepId is null)
    {
      throw new InvalidOperationException($"{nameof(RepId)} is required.");
    }

    return new()
    {
      Id = Id ?? 0,
      LoggedAt = LoggedAt?.ToUniversalTime() ?? DateTime.UtcNow,
      Inbox = (Inbox)Inbox,
      RepId = (int)RepId,
      TaskType = IsTask ? TaskType : null,
      MessageType = !IsTask ? MessageType : null,
      SaleOrderNumber = string.IsNullOrWhiteSpace(SaleOrderNumber) ? null : SaleOrderNumber
    };
  }
}
