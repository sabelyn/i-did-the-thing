namespace IDidTheThing.Core.Data.Entities;

using Microsoft.EntityFrameworkCore;

[Index(nameof(Value), IsUnique = true)]
public sealed class Keyword
{
  public int Id { get; set; }
  public required string Value { get; set => field = value.ToLowerInvariant().Trim(); }
}
