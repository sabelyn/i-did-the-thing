namespace IDidTheThing.App.Extensions;

using System.ComponentModel;
using System.Reflection;

public static class EnumExtensions
{
  public static string ToDisplayName<TEnum>(this TEnum value) where TEnum : struct, Enum =>
    typeof(TEnum).GetField(value.ToString())?.GetCustomAttribute<DescriptionAttribute>()?.Description
      ?? value.ToString();
}
