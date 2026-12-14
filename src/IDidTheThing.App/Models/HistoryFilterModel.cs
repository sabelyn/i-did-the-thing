namespace IDidTheThing.App.Models;

using Core.Enums;
using Core.Models;

public sealed class HistoryFilterModel
{
  public DateTime? From { get; set; }
  public DateTime? To { get; set; }
  public Inbox? Inbox { get; set; }
  public int? RepId { get; set; }
  public bool? IsTask { get; set; }
  public TaskType? TaskType { get; set; }
  public MessageType? MessageType { get; set; }
  public string? SaleOrderNumber { get; set; }
  public List<string> Keywords { get; set; } = [];

  public int ActiveCount =>
    (From is not null || To is not null ? 1 : 0)
    + (Inbox is not null ? 1 : 0)
    + (RepId is not null ? 1 : 0)
    + (IsTask is not null ? 1 : 0)
    + (!string.IsNullOrWhiteSpace(SaleOrderNumber) ? 1 : 0)
    + (Keywords.Count > 0 ? 1 : 0);

  public HistoryFilterModel Clone() => new()
  {
    From = From,
    To = To,
    Inbox = Inbox,
    RepId = RepId,
    IsTask = IsTask,
    TaskType = TaskType,
    MessageType = MessageType,
    SaleOrderNumber = SaleOrderNumber,
    Keywords = [.. Keywords]
  };

  public EntryFilterOptions ToOptions(int page, int limit)
  {
    var (from, to) = From > To ? (To, From) : (From, To);

    return new()
    {
      Page = page,
      Limit = limit,
      StartDate = from is { } start ? DateTime.SpecifyKind(start, DateTimeKind.Local) : null,
      EndDate = to is { } end ? DateTime.SpecifyKind(end, DateTimeKind.Local).AddMinutes(1).AddTicks(-1) : null,
      Inbox = Inbox,
      RepId = RepId,
      IsTask = IsTask,
      TaskType = IsTask == true ? TaskType : null,
      MessageType = IsTask == false ? MessageType : null,
      SaleOrderNumber = string.IsNullOrWhiteSpace(SaleOrderNumber) ? null : SaleOrderNumber.Trim(),
      Keywords = [.. Keywords]
    };
  }
}
