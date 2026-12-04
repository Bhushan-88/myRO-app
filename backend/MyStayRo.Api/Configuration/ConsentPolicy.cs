namespace MyStayRo.Api.Configuration;

/// <summary>
/// MYR-005 — approved consent wording baseline (legal to finalise).
/// </summary>
public static class ConsentPolicy
{
  public const string CurrentVersion = "1.2";
  public const string EffectiveDate = "2026-09-01";

  public const string Purpose = "Managed residential leasing via MyStayRo";

  public const string ConsentText =
    "I voluntarily opt in to MyStayRo managed residential leasing for my participating unit(s). " +
    "I authorise MyStayRo to list, verify, and coordinate leasing in line with project rules. " +
    "I may continue to use outside brokers. I understand withdrawal is subject to approved retention " +
    "and closure rules for active enquiries or tenancies.";
}