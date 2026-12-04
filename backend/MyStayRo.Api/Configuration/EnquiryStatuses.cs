namespace MyStayRo.Api.Configuration;

public static class EnquiryStatuses
{
  public static readonly string[] All =
  [
    "New",
    "Contact Pending",
    "Contacted",
    "Interested",
    "Documentation Pending",
    "Agreement in Progress",
    "Closed — Successful",
    "Closed — Unsuccessful",
    "Cancelled",
  ];

  public static bool IsValid(string? status) =>
    !string.IsNullOrWhiteSpace(status) && All.Contains(status.Trim(), StringComparer.Ordinal);
}