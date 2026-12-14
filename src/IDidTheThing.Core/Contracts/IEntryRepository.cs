namespace IDidTheThing.Core.Contracts;

using Data.Entities;
using Models;

public interface IEntryRepository
{
  Task AddEntry(Entry entry, List<string> keywords);
  Task<(List<Entry> Entries, int Total)> ListEntries(EntryFilterOptions? options = null);
}
