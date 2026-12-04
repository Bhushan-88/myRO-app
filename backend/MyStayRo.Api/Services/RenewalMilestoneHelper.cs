namespace MyStayRo.Api.Services;

/// <summary>RENT-004 / RENT-005 — 90 / 60 / 30-day milestones before tenancy end.</summary>
public static class RenewalMilestoneHelper
{
  public static int DaysUntilEnd(DateTime endDateUtc, DateTime? asOfUtc = null)
  {
    var today = (asOfUtc ?? DateTime.UtcNow).Date;
    return (endDateUtc.Date - today).Days;
  }

  /// <summary>Returns 90, 60, 30, or null when outside the renewal window or past end.</summary>
  public static int? CurrentMilestone(int daysUntilEnd)
  {
    if (daysUntilEnd < 0)
    {
      return null;
    }

    if (daysUntilEnd <= 30)
    {
      return 30;
    }

    if (daysUntilEnd <= 60)
    {
      return 60;
    }

    if (daysUntilEnd <= 90)
    {
      return 90;
    }

    return null;
  }

  public static bool IsInRenewalWindow(int daysUntilEnd) => daysUntilEnd is >= 0 and <= 90;
}