namespace IDidTheThing.Core.Data.Converters;

using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

public sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
  v => v.ToUniversalTime(),
  v => DateTime.SpecifyKind(v, DateTimeKind.Utc));
