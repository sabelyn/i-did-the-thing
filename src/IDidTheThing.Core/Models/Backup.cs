namespace IDidTheThing.Core.Models;

using System.Text.Json;
using System.Text.Json.Serialization;
using Enums;

public sealed record BackupFile(
  int Version,
  DateTime ExportedAt,
  List<BackupRep> Reps,
  List<string> Keywords,
  List<BackupEntry> Entries);

public sealed record BackupRep(int Id, string Name, bool IsRemoved);

public sealed record BackupEntry(
  Inbox Inbox,
  DateTime LoggedAt,
  int RepId,
  TaskType? TaskType,
  MessageType? MessageType,
  string? SaleOrderNumber,
  List<string> Keywords);

[JsonSourceGenerationOptions(
  JsonSerializerDefaults.Web,
  WriteIndented = true,
  UseStringEnumConverter = true,
  RespectNullableAnnotations = true,
  RespectRequiredConstructorParameters = true)]
[JsonSerializable(typeof(BackupFile))]
internal sealed partial class BackupJsonContext : JsonSerializerContext;
