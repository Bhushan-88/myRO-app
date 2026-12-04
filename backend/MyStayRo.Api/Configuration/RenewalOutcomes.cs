namespace MyStayRo.Api.Configuration;

public static class RenewalOutcomes
{
  public const string Pending = "Pending";
  public const string Renewing = "Renewing";
  public const string NotRenewing = "Not renewing";
  public const string Renewed = "Renewed";

  public static readonly string[] All = [Pending, Renewing, NotRenewing, Renewed];
}