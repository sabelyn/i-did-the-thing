namespace IDidTheThing.Core.Repositories;

using Contracts;
using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;

public sealed class EntryRepository(IDbContextFactory<AppDbContext> _dbFactory, IKeywordRepository _keywordRepo) : IEntryRepository
{
  public async Task AddEntry(Entry entry, List<string> keywords)
  {
    await _keywordRepo.AddMissingKeywords(keywords);

    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var kws = keywords.Select(kw => kw.Trim().ToLowerInvariant()).ToHashSet();
    entry.Keywords = await dbContext.Keywords.Where(kw => kws.Contains(kw.Value)).ToListAsync();

    dbContext.Entries.Add(entry);
    await dbContext.SaveChangesAsync();
  }
}
