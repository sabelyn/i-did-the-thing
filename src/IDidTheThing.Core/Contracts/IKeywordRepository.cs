namespace IDidTheThing.Core.Contracts;

public interface IKeywordRepository
{
  Task AddMissingKeywords(List<string> keywords);
  Task DeleteKeyword(string keyword);
  Task<List<string>> GetKeywords(string prefix = "");
  void InvalidateCache();
}
