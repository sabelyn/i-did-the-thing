namespace IDidTheThing.Core.Exceptions;

public sealed class RepNameConflictException(string name) : Exception($"Rep with name {name} already exists.");
