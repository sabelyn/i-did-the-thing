namespace IDidTheThing.Core.Tests.Services;

using System.Text;
using System.Text.Json.Nodes;
using IDidTheThing.Core.Data;
using IDidTheThing.Core.Data.Entities;
using IDidTheThing.Core.Enums;
using IDidTheThing.Core.Exceptions;
using IDidTheThing.Core.Repositories;
using IDidTheThing.Core.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

public sealed class BackupServiceTests : IDisposable
{
  private readonly SqliteConnection _connection;
  private readonly TestDbFactory _dbFactory;
  private readonly KeywordRepository _keywordRepo;
  private readonly BackupService _service;

  public BackupServiceTests()
  {
    _connection = new SqliteConnection("Data Source=:memory:");
    _connection.Open();
    _dbFactory = new TestDbFactory(new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options);
    using (var db = _dbFactory.CreateDbContext())
    {
      db.Database.Migrate();
    }
    _keywordRepo = new KeywordRepository(_dbFactory);
    _service = new BackupService(_dbFactory, _keywordRepo);
  }

  public void Dispose() => _connection.Dispose();

  [Fact]
  public async Task Import_RestoresExportedData()
  {
    await Seed();
    var before = await Snapshot();
    var backup = await ExportToBytes();

    await using (var db = _dbFactory.CreateDbContext())
    {
      await db.Entries.ExecuteDeleteAsync();
      db.Reps.Add(new Rep { Name = "Someone New" });
      await db.SaveChangesAsync();
    }

    await _service.Import(new MemoryStream(backup));

    Assert.Equal(before, await Snapshot());
  }

  [Fact]
  public async Task Export_WritesVersionAndStringEnums()
  {
    await Seed();

    var json = JsonNode.Parse(await ExportToBytes())!;

    Assert.Equal(BackupService.CurrentVersion, json["version"]!.GetValue<int>());
    var entries = json["entries"]!.AsArray();
    Assert.Contains(entries, e => e!["taskType"]?.GetValue<string>() == "Order");
    Assert.Contains(entries, e => e!["inbox"]!.GetValue<string>() == "Mb");
  }

  [Fact]
  public async Task Import_RefreshesKeywordCache()
  {
    await Seed();
    var backup = await ExportToBytes();
    await _keywordRepo.DeleteKeyword("rush");
    await _keywordRepo.AddMissingKeywords(["temporary"]);

    await _service.Import(new MemoryStream(backup));

    Assert.Equal(["freight", "orphan", "rush"], await _keywordRepo.GetKeywords());
  }

  [Theory]
  [InlineData("not json at all")]
  [InlineData("null")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": [], "keywords": [] }""")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": null, "keywords": [], "entries": [] }""")]
  [InlineData("""{ "version": 99, "exportedAt": "2026-12-14T00:00:00Z", "reps": [], "keywords": [], "entries": [] }""")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": [{ "id": 1, "name": "A", "isRemoved": false }, { "id": 2, "name": "a", "isRemoved": false }], "keywords": [], "entries": [] }""")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": [], "keywords": [], "entries": [{ "inbox": "Personal", "loggedAt": "2026-12-14T00:00:00Z", "repId": 7, "taskType": "Order", "messageType": null, "saleOrderNumber": null, "keywords": [] }] }""")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": [{ "id": 1, "name": "A", "isRemoved": false }], "keywords": [], "entries": [{ "inbox": "Personal", "loggedAt": "2026-12-14T00:00:00Z", "repId": 1, "taskType": "Order", "messageType": "Other", "saleOrderNumber": null, "keywords": [] }] }""")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": [{ "id": 1, "name": "A", "isRemoved": false }], "keywords": [], "entries": [{ "inbox": "Nope", "loggedAt": "2026-12-14T00:00:00Z", "repId": 1, "taskType": "Order", "messageType": null, "saleOrderNumber": null, "keywords": [] }] }""")]
  [InlineData("""{ "version": 1, "exportedAt": "2026-12-14T00:00:00Z", "reps": [{ "id": 1, "name": "A", "isRemoved": false }], "keywords": [], "entries": [{ "inbox": 42, "loggedAt": "2026-12-14T00:00:00Z", "repId": 1, "taskType": "Order", "messageType": null, "saleOrderNumber": null, "keywords": [] }] }""")]
  public async Task Import_RejectsBadFilesAndLeavesDataAlone(string json)
  {
    await Seed();
    var before = await Snapshot();

    await Assert.ThrowsAsync<InvalidBackupException>(() => _service.Import(new MemoryStream(Encoding.UTF8.GetBytes(json))));

    Assert.Equal(before, await Snapshot());
  }

  private async Task<byte[]> ExportToBytes()
  {
    using var stream = new MemoryStream();
    await _service.Export(stream);
    return stream.ToArray();
  }

  private async Task Seed()
  {
    await using var db = _dbFactory.CreateDbContext();
    var alice = new Rep { Name = "Alice" };
    var ben = new Rep { Name = "Ben", IsRemoved = true };
    var rush = new Keyword { Value = "rush" };
    var freight = new Keyword { Value = "freight" };
    db.AddRange(alice, ben, rush, freight, new Keyword { Value = "orphan" });
    db.Entries.AddRange(
      new Entry
      {
        Inbox = Inbox.Personal,
        LoggedAt = new DateTime(2026, 12, 14, 15, 30, 0, DateTimeKind.Utc),
        Rep = alice,
        TaskType = TaskType.Order,
        SaleOrderNumber = "SO-1001",
        Keywords = [rush, freight]
      },
      new Entry
      {
        Inbox = Inbox.Mb,
        LoggedAt = new DateTime(2026, 12, 13, 9, 0, 0, DateTimeKind.Utc),
        Rep = ben,
        MessageType = MessageType.Cc
      });
    await db.SaveChangesAsync();
  }

  private async Task<List<string>> Snapshot()
  {
    await using var db = _dbFactory.CreateDbContext();
    var reps = await db.Reps.OrderBy(r => r.Name)
      .Select(r => $"rep {r.Name} removed={r.IsRemoved}")
      .ToListAsync();
    var keywords = await db.Keywords.OrderBy(k => k.Value)
      .Select(k => $"keyword {k.Value}")
      .ToListAsync();
    var entries = (await db.Entries.Include(e => e.Rep).Include(e => e.Keywords).ToListAsync())
      .Select(e => $"entry {e.Rep.Name} {e.Inbox} {e.LoggedAt:O} {e.TaskType} {e.MessageType} {e.SaleOrderNumber} [{string.Join(",", e.Keywords.Select(k => k.Value).Order())}]")
      .Order();
    return [.. reps, .. keywords, .. entries];
  }

  private sealed class TestDbFactory(DbContextOptions<AppDbContext> options) : IDbContextFactory<AppDbContext>
  {
    public AppDbContext CreateDbContext() => new(options);
  }
}
