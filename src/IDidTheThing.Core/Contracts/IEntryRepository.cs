namespace IDidTheThing.Core.Contracts;

using Data.Entities;

public interface IEntryRepository
{
  Task AddEntry(Entry entry, List<string> keywords);
}
