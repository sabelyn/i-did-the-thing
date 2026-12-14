namespace IDidTheThing.Core.Repositories;

using Contracts;
using Data;
using Data.Entities;
using Exceptions;
using Microsoft.EntityFrameworkCore;

public sealed class RepRepository(IDbContextFactory<AppDbContext> _dbFactory) : IRepRepository
{
  public async Task<Rep> AddRep(string name)
  {
    var n = name.Trim();
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var existing = await dbContext.Reps.FirstOrDefaultAsync(r => r.Name == n);
    if (existing is not null)
    {
      throw new RepNameConflictException(n, existing.IsRemoved ? existing.Id : null);
    }

    var rep = new Rep()
    {
      Name = n
    };
    dbContext.Add(rep);
    await dbContext.SaveChangesAsync();
    return rep;
  }

  public async Task<List<Rep>> GetReps(bool includeRemoved = false)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var q = dbContext.Reps.AsNoTracking();
    if (!includeRemoved)
    {
      q = q.Where(r => !r.IsRemoved);
    }
    return await q.OrderBy(r => r.Name).ToListAsync();
  }

  public async Task RemoveRep(int id)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var count = await dbContext.Reps.Where(r => r.Id == id)
    .ExecuteUpdateAsync(e => e.SetProperty(r => r.IsRemoved, true));
    if (count == 0)
    {
      throw new NotFoundException<Rep>(id);
    }
  }

  public async Task RestoreRep(int id)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var count = await dbContext.Reps.Where(r => r.Id == id)
    .ExecuteUpdateAsync(e => e.SetProperty(r => r.IsRemoved, false));
    if (count == 0)
    {
      throw new NotFoundException<Rep>(id);
    }
  }

  public async Task<Rep> UpdateRepName(int id, string name)
  {
    await using var dbContext = await _dbFactory.CreateDbContextAsync();
    var n = name.Trim();
    var rep = await dbContext.Reps.FindAsync(id);
    if (rep is null)
    {
      throw new NotFoundException<Rep>(id);
    }
    else if (rep.Name == n)
    {
      return rep;
    }

    var existing = await dbContext.Reps.FirstOrDefaultAsync(r => r.Name == n && r.Id != id);
    if (existing is not null)
    {
      throw new RepNameConflictException(n, existing.IsRemoved ? existing.Id : null);
    }

    rep.Name = n;
    await dbContext.SaveChangesAsync();
    return rep;
  }
}
