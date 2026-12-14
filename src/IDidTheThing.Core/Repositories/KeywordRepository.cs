namespace IDidTheThing.Core.Repositories;

using Contracts;
using Data;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Models;

public sealed class KeywordRepository(IDbContextFactory<AppDbContext> _dbFactory) : IKeywordRepository
{
  private KeywordLookup? _kwLookup;

  public async Task AddMissingKeywords(List<string> keywords)
  {
    _kwLookup ??= await BuildKeywordLookup();
    var toAdd = keywords.Where(kw => !_kwLookup.Contains(kw))
      .Select(kw => kw.Trim().ToLowerInvariant())
      .Where(kw => kw != string.Empty)
      .ToHashSet();
    if (toAdd.Count > 0)
    {
      await using var dbContext = await _dbFactory.CreateDbContextAsync();
      dbContext.Keywords.AddRange(toAdd.Select(kw => new Keyword()
      {
        Value = kw
      }));
      await dbContext.SaveChangesAsync();
      _kwLookup.AddRange(toAdd);
    }
  }

  public async Task DeleteKeyword(string keyword)
  {
    _kwLookup ??= await BuildKeywordLookup();
    if (!_kwLookup.Contains(keyword))
    {
      return;
    }

    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    await dbContext.Keywords.Where(kw => kw.Value == keyword.Trim().ToLowerInvariant()).ExecuteDeleteAsync();
    _kwLookup.Remove(keyword);
  }

  public async Task<List<string>> GetKeywords(string prefix = "")
  {
    _kwLookup ??= await BuildKeywordLookup();
    var found = _kwLookup.GetWords(prefix);
    found.Sort();
    return found;
  }

  public void InvalidateCache() => _kwLookup = null;

  private async Task<KeywordLookup> BuildKeywordLookup()
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var keywords = await dbContext.Keywords.Select(k => k.Value).ToListAsync();
    return new(new(keywords));
  }
}
