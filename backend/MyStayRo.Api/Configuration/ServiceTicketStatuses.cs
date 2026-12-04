namespace MyStayRo.Api.Configuration;

public static class ServiceTicketStatuses
{
  public const string Open = "Open";
  public const string InProgress = "In Progress";
  public const string Resolved = "Resolved";
  public const string Closed = "Closed";

  public static readonly string[] All = [Open, InProgress, Resolved, Closed];
}

public static class ServiceTicketCategories
{
  public const string Maintenance = "Maintenance";
  public const string Billing = "Billing";
  public const string Access = "Access";
  public const string Other = "Other";

  public static readonly string[] All = [Maintenance, Billing, Access, Other];
}