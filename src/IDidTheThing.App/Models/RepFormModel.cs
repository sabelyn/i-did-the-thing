namespace IDidTheThing.App.Models;

using System.ComponentModel.DataAnnotations;

public sealed class RepFormModel
{
  [Required(ErrorMessage = "Enter a name.")]
  public string Name { get; set; } = "";
}
