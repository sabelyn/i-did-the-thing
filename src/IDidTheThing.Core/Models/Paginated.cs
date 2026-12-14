namespace IDidTheThing.Core.Models;

public sealed record class Paginated<T>(IReadOnlyList<T> Data)
{
  public required int Limit { get; init; }
  public required int Page { get; init; }
  public required int Total { get; init; }

  public bool HasNext => Page < TotalPages;
  public bool HasPrev => Page > 1;
  public int TotalPages => (int)Math.Ceiling((double)Total / Limit);
}
