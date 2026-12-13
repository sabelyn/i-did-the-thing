namespace IDidTheThing.App.Validation;

using System.ComponentModel.DataAnnotations;

[AttributeUsage(AttributeTargets.Property)]
public sealed class RequiredWhenAttribute(string dependentProperty, object expectedValue)
  : ValidationAttribute("{0} is required.")
{
  public override bool RequiresValidationContext => true;

  protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
  {
    var actual = validationContext.ObjectType
      .GetProperty(dependentProperty)?
      .GetValue(validationContext.ObjectInstance);

    if (!Equals(actual, expectedValue) || value is not null)
    {
      return ValidationResult.Success;
    }

    return new ValidationResult(
      FormatErrorMessage(validationContext.DisplayName),
      validationContext.MemberName is { } member ? [member] : null);
  }
}
