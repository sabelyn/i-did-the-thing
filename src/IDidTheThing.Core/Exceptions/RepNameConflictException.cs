namespace IDidTheThing.Core.Exceptions;

public sealed class RepNameConflictException : Exception
{
  public int? RemovedRepId { get; }

  public RepNameConflictException(string name, int? removedRepId = null)
  : base($"Rep with name {name} already exists{(removedRepId != null ? " but has been removed" : "")}.")
  {
    RemovedRepId = removedRepId;
  }
}
