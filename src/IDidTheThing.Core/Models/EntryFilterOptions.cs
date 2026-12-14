namespace IDidTheThing.Core.Models;

using Enums;

public sealed record class EntryFilterOptions
{
  public DateTime? EndDate { get; set; }
  public Inbox? Inbox { get; set; }
  public bool? IsTask { get; set; }
  public List<string> Keywords { get; set; } = [];
  public int Limit { get; set; } = 100;
  public MessageType? MessageType { get; set; }
  public int Page { get; set; } = 1;
  public int? RepId { get; set; }
  public string? SaleOrderNumber { get; set; }
  public DateTime? StartDate { get; set; }
  public TaskType? TaskType { get; set; }
}
