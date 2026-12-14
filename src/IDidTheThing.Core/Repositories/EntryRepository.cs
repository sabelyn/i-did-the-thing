namespace IDidTheThing.Core.Repositories;

using Contracts;
using Data;
using Data.Entities;
using Exceptions;
using Microsoft.EntityFrameworkCore;
using Models;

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

  public async Task DeleteEntry(int id)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    await dbContext.Entries.Where(e => e.Id == id).ExecuteDeleteAsync();
  }

  public async Task<Paginated<Entry>> ListEntries(EntryFilterOptions? options = null)
  {
    var opts = options ?? new();
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var query = ApplyFilters(dbContext.Entries.AsNoTracking(), opts);
    var total = await query.CountAsync();

    var page = Math.Max(opts.Page, 1);
    var limit = Math.Clamp(opts.Limit, 10, 100);
    var entries = await query.OrderByDescending(e => e.LoggedAt)
      .ThenByDescending(e => e.Id)
      .Skip((page - 1) * limit)
      .Take(limit)
      .Include(e => e.Rep)
      .Include(e => e.Keywords)
      .ToListAsync();

    return new(entries)
    {
      Page = page,
      Limit = limit,
      Total = total
    };
  }

  private static IQueryable<Entry> ApplyFilters(IQueryable<Entry> query, EntryFilterOptions options)
  {
    var q = query;
    var keywords = options.Keywords.Select(k => k.Trim().ToLowerInvariant()).ToHashSet();
    var startDate = options.StartDate?.ToUniversalTime();
    var endDate = options.EndDate?.ToUniversalTime();

    if (options.RepId is int repId)
    {
      q = q.Where(e => e.RepId == repId);
    }
    if (startDate is { } start)
    {
      q = q.Where(e => e.LoggedAt >= start);
    }
    if (endDate is { } end)
    {
      q = q.Where(e => e.LoggedAt <= end);
    }
    if (options.Inbox is { } inbox)
    {
      q = q.Where(e => e.Inbox == inbox);
    }
    if (!string.IsNullOrWhiteSpace(options.SaleOrderNumber))
    {
      var num = options.SaleOrderNumber.Trim();
      q = q.Where(e => e.SaleOrderNumber == num);
    }

    if (options.IsTask == true && options.TaskType is null)
    {
      q = q.Where(e => e.TaskType != null);
    }
    else if (options.IsTask == false && options.MessageType == null)
    {
      q = q.Where(e => e.MessageType != null);
    }
    else if (options.TaskType is { } taskType)
    {
      q = q.Where(e => e.TaskType == taskType);
    }
    else if (options.MessageType is { } messageType)
    {
      q = q.Where(e => e.MessageType == messageType);
    }

    if (keywords.Count > 0)
    {
      q = q.Where(e => e.Keywords.Any(k => keywords.Contains(k.Value)));
    }

    return q;
  }

  public async Task UpdateEntry(Entry entry, List<string> keywords)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var toUpdate = await dbContext.Entries
      .Include(e => e.Keywords)
      .FirstOrDefaultAsync(e => e.Id == entry.Id);
    if (toUpdate is null)
    {
      throw new NotFoundException<Entry>(entry.Id);
    }

    await _keywordRepo.AddMissingKeywords(keywords);
    var kws = keywords.Select(k => k.Trim().ToLowerInvariant()).ToHashSet();

    toUpdate.Inbox = entry.Inbox;
    toUpdate.RepId = entry.RepId;
    toUpdate.TaskType = entry.TaskType;
    toUpdate.MessageType = !entry.IsTask ? entry.MessageType : null;
    toUpdate.SaleOrderNumber = entry.SaleOrderNumber;
    toUpdate.LoggedAt = entry.LoggedAt;
    toUpdate.Keywords = await dbContext.Keywords.Where(k => kws.Contains(k.Value)).ToListAsync();

    await dbContext.SaveChangesAsync();
  }
}
