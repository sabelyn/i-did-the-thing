namespace IDidTheThing.Core.Contracts;

using Data.Entities;
using Models;

public interface IEntryRepository
{
  Task AddEntry(Entry entry, List<string> keywords);
  Task DeleteEntry(int id);
  Task<Paginated<Entry>> ListEntries(EntryFilterOptions? options = null);
  Task UpdateEntry(Entry entry, List<string> keywords);
}
