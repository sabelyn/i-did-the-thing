namespace IDidTheThing.Core.Exceptions;

public sealed class NotFoundException<T>(int id) : Exception($"{typeof(T).Name} with ID {id} could not be found.");
