namespace IDidTheThing.Core.Services;

using System.Text.Json;
using Contracts;
using Data;
using Data.Entities;
using Exceptions;
using Microsoft.EntityFrameworkCore;
using Models;

public sealed class BackupService(IDbContextFactory<AppDbContext> _dbFactory, IKeywordRepository _keywordRepo) : IBackupService
{
  public const int CurrentVersion = 1;

  public async Task Export(Stream destination)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();

    var reps = await dbContext.Reps.AsNoTracking()
      .OrderBy(r => r.Id)
      .Select(r => new BackupRep(r.Id, r.Name, r.IsRemoved))
      .ToListAsync();
    var keywords = await dbContext.Keywords.AsNoTracking()
      .OrderBy(k => k.Value)
      .Select(k => k.Value)
      .ToListAsync();
    var entries = await dbContext.Entries.AsNoTracking()
      .OrderBy(e => e.LoggedAt)
      .ThenBy(e => e.Id)
      .Select(e => new BackupEntry(
        e.Inbox,
        e.LoggedAt,
        e.RepId,
        e.TaskType,
        e.MessageType,
        e.SaleOrderNumber,
        e.Keywords.OrderBy(k => k.Value).Select(k => k.Value).ToList()))
      .ToListAsync();

    var backup = new BackupFile(CurrentVersion, DateTime.UtcNow, reps, keywords, entries);
    await JsonSerializer.SerializeAsync(destination, backup, BackupJsonContext.Default.BackupFile);
  }

  public async Task Import(Stream source)
  {
    var backup = await Read(source);
    Validate(backup);

    var reps = backup.Reps.ToDictionary(
      r => r.Id,
      r => new Rep { Name = r.Name.Trim(), IsRemoved = r.IsRemoved });
    var keywords = backup.Keywords
      .Concat(backup.Entries.SelectMany(e => e.Keywords))
      .Select(NormalizeKeyword)
      .Where(k => k.Length > 0)
      .Distinct()
      .ToDictionary(k => k, k => new Keyword { Value = k });
    var entries = backup.Entries.Select(e => new Entry
    {
      Inbox = e.Inbox,
      LoggedAt = e.LoggedAt,
      Rep = reps[e.RepId],
      TaskType = e.TaskType,
      MessageType = e.MessageType,
      SaleOrderNumber = e.SaleOrderNumber,
      Keywords = e.Keywords
        .Select(NormalizeKeyword)
        .Where(k => k.Length > 0)
        .Distinct()
        .Select(k => keywords[k])
        .ToList()
    });

    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    await using var transaction = await dbContext.Database.BeginTransactionAsync();

    await dbContext.Entries.ExecuteDeleteAsync();
    await dbContext.Keywords.ExecuteDeleteAsync();
    await dbContext.Reps.ExecuteDeleteAsync();

    dbContext.Reps.AddRange(reps.Values);
    dbContext.Keywords.AddRange(keywords.Values);
    dbContext.Entries.AddRange(entries);
    await dbContext.SaveChangesAsync();

    await transaction.CommitAsync();
    _keywordRepo.InvalidateCache();
  }

  private static async Task<BackupFile> Read(Stream source)
  {
    try
    {
      return await JsonSerializer.DeserializeAsync(source, BackupJsonContext.Default.BackupFile)
        ?? throw new InvalidBackupException("That file isn't a backup from this app.");
    }
    catch (JsonException ex)
    {
      throw new InvalidBackupException("That file isn't a backup from this app.", ex);
    }
  }

  private static void Validate(BackupFile backup)
  {
    if (backup.Version > CurrentVersion)
    {
      throw new InvalidBackupException("That backup is from a newer version of the app.");
    }
    if (backup.Version < 1)
    {
      throw new InvalidBackupException("That file isn't a backup from this app.");
    }

    var repIds = new HashSet<int>();
    var repNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    foreach (var rep in backup.Reps)
    {
      if (string.IsNullOrWhiteSpace(rep.Name))
      {
        throw new InvalidBackupException("That backup has a rep with no name.");
      }
      if (!repIds.Add(rep.Id) || !repNames.Add(rep.Name.Trim()))
      {
        throw new InvalidBackupException($"That backup has {rep.Name.Trim()} in it more than once.");
      }
    }

    foreach (var entry in backup.Entries)
    {
      if (!repIds.Contains(entry.RepId))
      {
        throw new InvalidBackupException("That backup has an entry for a rep that isn't in it.");
      }
      if ((entry.TaskType is null) == (entry.MessageType is null))
      {
        throw new InvalidBackupException("That backup has an entry that isn't a task or a message.");
      }
      if (!Enum.IsDefined(entry.Inbox)
        || entry.TaskType is { } t && !Enum.IsDefined(t)
        || entry.MessageType is { } m && !Enum.IsDefined(m))
      {
        throw new InvalidBackupException("That backup has an entry with a type this app doesn't know.");
      }
    }
  }

  private static string NormalizeKeyword(string keyword) => keyword.Trim().ToLowerInvariant();
}
