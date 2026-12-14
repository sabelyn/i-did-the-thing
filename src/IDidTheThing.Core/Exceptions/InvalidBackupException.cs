namespace IDidTheThing.Core.Exceptions;

public sealed class InvalidBackupException(string message, Exception? inner = null) : Exception(message, inner);
