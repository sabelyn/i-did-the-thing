namespace IDidTheThing.Core.Enums;

using System.ComponentModel;

public enum MessageType
{
  [Description("Showroom Response")] ShowroomResponse,
  [Description("Carbon Copied")] Cc,
  Redirected,
  [Description("Auto-Replied")] AutoReplied,
  [Description("Duplicate Request")] DuplicateRequest,
  Other
}
