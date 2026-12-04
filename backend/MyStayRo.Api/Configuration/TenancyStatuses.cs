namespace MyStayRo.Api.Configuration;

public static class TenancyStatuses
{
  public const string Active = "Active";
  public const string Ended = "Ended";

  public static readonly string[] All = [Active, Ended];
}

public static class AgreementStatuses
{
  public const string Prepared = "Prepared";
  public const string Signed = "Signed";

  public static readonly string[] All = [Prepared, Signed];
}