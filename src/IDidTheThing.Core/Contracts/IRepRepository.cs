namespace IDidTheThing.Core.Contracts;

using Data.Entities;

public interface IRepRepository
{
  Task<Rep> AddRep(string name);
  Task<List<Rep>> GetReps(bool includeRemoved = false);
  Task RemoveRep(int id);
  Task RestoreRep(int id);
  Task<Rep> UpdateRepName(int id, string name);
}
