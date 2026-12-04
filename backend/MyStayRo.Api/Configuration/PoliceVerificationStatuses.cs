namespace MyStayRo.Api.Configuration;

public static class PoliceVerificationStatuses
{
  public const string NotRequired = "Not Required";
  public const string Pending = "Pending";
  public const string InProgress = "In Progress";
  public const string Completed = "Completed";

  public static readonly string[] All = [NotRequired, Pending, InProgress, Completed];

  public static bool IsValid(string? value) =>
    !string.IsNullOrWhiteSpace(value) && All.Contains(value.Trim(), StringComparer.Ordinal);
}