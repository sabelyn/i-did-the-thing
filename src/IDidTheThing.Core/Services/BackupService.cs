namespace IDidTheThing.Core.Services;

using Contracts;
using Data;
using Microsoft.EntityFrameworkCore;

public sealed class BackupService(IDbContextFactory<AppDbContext> _dbFactory) : IBackupService
{
  public Task Export(Stream destination) => throw new NotImplementedException();

  public Task Import(Stream source) => throw new NotImplementedException();
}
