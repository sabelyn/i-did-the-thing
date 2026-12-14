namespace IDidTheThing.App.Models;

using System.ComponentModel.DataAnnotations;
using Core.Data.Entities;
using Core.Enums;
using Validation;

public sealed class EntryFormModel
{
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
      Inbox = (Inbox)Inbox,
      RepId = (int)RepId,
      TaskType = IsTask ? TaskType : null,
      MessageType = !IsTask ? MessageType : null,
      SaleOrderNumber = string.IsNullOrWhiteSpace(SaleOrderNumber) ? null : SaleOrderNumber
    };
  }
}
