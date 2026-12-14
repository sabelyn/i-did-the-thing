namespace IDidTheThing.Core.Contracts;

public interface IBackupService
{
  Task Export(Stream destination);
  Task Import(Stream source);
}
