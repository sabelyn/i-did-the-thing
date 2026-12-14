namespace IDidTheThing.Core.Models;

public class KeywordNode
{
  private readonly Dictionary<char, KeywordNode> _children = [];
  protected virtual bool End { get; set; }

  public bool IsEmpty => _children.Count is 0 && !End;

  public virtual void Add(string txt)
  {
    if (txt.Length == 0)
    {
      End = true;
      return;
    }
    var l = txt[0];
    if (!_children.ContainsKey(l))
    {
      _children[l] = new();
    }
    _children[l].Add(txt.Substring(1));
  }

  public virtual bool Contains(string txt)
  {
    if (txt.Length == 0)
    {
      return End;
    }
    var l = txt[0];
    if (_children.TryGetValue(l, out var node))
    {
      return node.Contains(txt.Substring(1));
    }
    return false;
  }

  public virtual List<string> GetWords(string prefix)
  {
    var words = new List<string>();
    if (End)
    {
      words.Add(prefix);
    }
    foreach (var (l, node) in _children)
    {
      words.AddRange(node.GetWords(prefix + l));
    }

    return words;
  }

  public virtual void Remove(string txt)
  {
    var l = txt[0];
    if (_children.TryGetValue(l, out var node))
    {
      if (txt.Length == 1)
      {
        node.End = false;
      }
      else
      {
        node.Remove(txt.Substring(1));
      }
      if (node.IsEmpty)
      {
        _children.Remove(l);
      }
    }
  }

  public KeywordNode? Get(char c) => _children.GetValueOrDefault(c);
}

public sealed class KeywordLookup : KeywordNode
{
  protected override bool End
  {
    get => false;
    set => throw new NotSupportedException();
  }

  public KeywordLookup(HashSet<string> words)
  {
    AddRange(words);
  }

  public override void Add(string txt)
  {
    var t = txt.Trim().ToLowerInvariant();
    if (t.Length > 0)
    {
      base.Add(t);
    }
  }

  public void AddRange(IEnumerable<string> words)
  {
    foreach (var word in words)
    {
      Add(word);
    }
  }

  public override bool Contains(string txt)
  {
    var t = txt.Trim().ToLowerInvariant();
    return t.Length > 0 && base.Contains(t);
  }

  public override List<string> GetWords(string prefix)
  {
    var p = prefix.Trim().ToLowerInvariant();
    if (p.Length == 0)
    {
      return base.GetWords("");
    }
    KeywordNode? level = this;
    for (var i = 0; i < p.Length; i++)
    {
      var c = p[i];
      level = level.Get(c);
      if (level is null)
      {
        break;
      }
    }
    return level?.GetWords(p) ?? [];
  }

  public override void Remove(string txt)
  {
    var t = txt.Trim().ToLowerInvariant();
    if (t.Length > 0)
    {
      base.Remove(t);
    }
  }
}
