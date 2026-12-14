namespace IDidTheThing.Core.Tests.Models;

using IDidTheThing.Core.Models;

public class KeywordLookupTests
{
  private static KeywordLookup Create(params string[] words) => new([.. words]);

  private static List<string> Sorted(List<string> words)
  {
    words.Sort(StringComparer.Ordinal);
    return words;
  }

  [Fact]
  public void Constructor_NormalizesWords()
  {
    var lookup = Create("  Alpha ", "BETA");

    Assert.Equal(["alpha", "beta"], Sorted(lookup.GetWords("")));
  }

  [Fact]
  public void Constructor_IgnoresBlankWords()
  {
    var lookup = Create("", "   ", "alpha");

    Assert.Equal(["alpha"], lookup.GetWords(""));
  }

  [Fact]
  public void Constructor_EmptySet_HasNoWords()
  {
    var lookup = Create();

    Assert.Empty(lookup.GetWords(""));
    Assert.True(lookup.IsEmpty);
  }

  [Theory]
  [InlineData("cat")]
  [InlineData("CAT")]
  [InlineData("  cat  ")]
  public void Contains_MatchesNormalizedInput(string input)
  {
    var lookup = Create("cat");

    Assert.True(lookup.Contains(input));
  }

  [Theory]
  [InlineData("ca")]
  [InlineData("cats")]
  [InlineData("dog")]
  [InlineData("")]
  [InlineData("   ")]
  public void Contains_ReturnsFalseForNonWords(string input)
  {
    var lookup = Create("cat");

    Assert.False(lookup.Contains(input));
  }

  [Fact]
  public void Contains_PrefixThatIsAlsoAWord_ReturnsTrue()
  {
    var lookup = Create("car", "card");

    Assert.True(lookup.Contains("car"));
    Assert.True(lookup.Contains("card"));
  }

  [Fact]
  public void Add_NormalizesWord()
  {
    var lookup = Create();

    lookup.Add("  Hello ");

    Assert.True(lookup.Contains("hello"));
    Assert.Equal(["hello"], lookup.GetWords(""));
  }

  [Theory]
  [InlineData("")]
  [InlineData("   ")]
  public void Add_IgnoresBlankWords(string input)
  {
    var lookup = Create();

    lookup.Add(input);

    Assert.Empty(lookup.GetWords(""));
    Assert.True(lookup.IsEmpty);
  }

  [Fact]
  public void Add_Duplicate_DoesNotDuplicateResults()
  {
    var lookup = Create("cat");

    lookup.Add("cat");
    lookup.Add("CAT");

    Assert.Equal(["cat"], lookup.GetWords(""));
  }

  [Fact]
  public void AddRange_AddsAllWords()
  {
    var lookup = Create();

    lookup.AddRange(["one", "two", "three"]);

    Assert.Equal(["one", "three", "two"], Sorted(lookup.GetWords("")));
  }

  [Fact]
  public void GetWords_EmptyPrefix_ReturnsAllWords()
  {
    var lookup = Create("cat", "car", "dog");

    Assert.Equal(["car", "cat", "dog"], Sorted(lookup.GetWords("")));
  }

  [Fact]
  public void GetWords_SingleCharacterPrefix_ReturnsMatchingWords()
  {
    var lookup = Create("cat", "car", "dog");

    Assert.Equal(["car", "cat"], Sorted(lookup.GetWords("c")));
  }

  [Fact]
  public void GetWords_MultiCharacterPrefix_ReturnsMatchingWords()
  {
    var lookup = Create("card", "care", "cat", "dog");

    Assert.Equal(["card", "care"], Sorted(lookup.GetWords("car")));
  }

  [Fact]
  public void GetWords_PrefixThatIsAWord_IncludesThatWord()
  {
    var lookup = Create("car", "card", "cat");

    Assert.Equal(["car", "card"], Sorted(lookup.GetWords("car")));
  }

  [Fact]
  public void GetWords_ExactWordWithNoExtensions_ReturnsOnlyThatWord()
  {
    var lookup = Create("cat", "car");

    Assert.Equal(["cat"], lookup.GetWords("cat"));
  }

  [Theory]
  [InlineData("CA")]
  [InlineData("  ca  ")]
  public void GetWords_NormalizesPrefix(string prefix)
  {
    var lookup = Create("cat", "car", "dog");

    Assert.Equal(["car", "cat"], Sorted(lookup.GetWords(prefix)));
  }

  [Theory]
  [InlineData("x")]
  [InlineData("cx")]
  [InlineData("cats")]
  [InlineData("a")]
  public void GetWords_NoMatches_ReturnsEmpty(string prefix)
  {
    var lookup = Create("cat", "car");

    Assert.Empty(lookup.GetWords(prefix));
  }

  [Fact]
  public void GetWords_WhitespacePrefix_ReturnsAllWords()
  {
    var lookup = Create("cat", "dog");

    Assert.Equal(["cat", "dog"], Sorted(lookup.GetWords("   ")));
  }

  [Fact]
  public void Remove_RemovesWord()
  {
    var lookup = Create("cat", "dog");

    lookup.Remove("cat");

    Assert.False(lookup.Contains("cat"));
    Assert.Equal(["dog"], lookup.GetWords(""));
  }

  [Fact]
  public void Remove_NormalizesInput()
  {
    var lookup = Create("cat");

    lookup.Remove("  CAT ");

    Assert.False(lookup.Contains("cat"));
  }

  [Fact]
  public void Remove_KeepsWordsSharingPrefix()
  {
    var lookup = Create("car", "cat");

    lookup.Remove("cat");

    Assert.True(lookup.Contains("car"));
    Assert.Equal(["car"], lookup.GetWords("ca"));
  }

  [Fact]
  public void Remove_ShorterWord_KeepsLongerWord()
  {
    var lookup = Create("car", "card");

    lookup.Remove("car");

    Assert.False(lookup.Contains("car"));
    Assert.True(lookup.Contains("card"));
    Assert.Equal(["card"], lookup.GetWords("car"));
  }

  [Fact]
  public void Remove_LongerWord_KeepsShorterWord()
  {
    var lookup = Create("car", "card");

    lookup.Remove("card");

    Assert.True(lookup.Contains("car"));
    Assert.False(lookup.Contains("card"));
    Assert.Equal(["car"], lookup.GetWords("car"));
  }

  [Theory]
  [InlineData("dog")]
  [InlineData("ca")]
  [InlineData("cats")]
  [InlineData("")]
  [InlineData("   ")]
  public void Remove_NonWord_LeavesLookupUnchanged(string input)
  {
    var lookup = Create("cat", "car");

    lookup.Remove(input);

    Assert.Equal(["car", "cat"], Sorted(lookup.GetWords("")));
  }

  [Fact]
  public void Remove_LastWord_PrunesAllNodes()
  {
    var lookup = Create("card");

    lookup.Remove("card");

    Assert.True(lookup.IsEmpty);
    Assert.Empty(lookup.GetWords("c"));
  }

  [Fact]
  public void Remove_ThenAddAgain_RestoresWord()
  {
    var lookup = Create("cat");

    lookup.Remove("cat");
    lookup.Add("cat");

    Assert.True(lookup.Contains("cat"));
    Assert.Equal(["cat"], lookup.GetWords("c"));
  }
}
