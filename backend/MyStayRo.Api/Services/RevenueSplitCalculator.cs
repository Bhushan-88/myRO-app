using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Services;

/// <summary>REV-002 / D-008 — 60/40 pre-society; 60/20/20 post; fee basis = one month agreed rent.</summary>
public static class RevenueSplitCalculator
{
  public static bool UsesPostSocietySplit(Project project, DateTime feeReferenceDateUtc)
  {
    if (!project.SocietyFormed)
    {
      return false;
    }

    if (project.SocietyFormedEffectiveDate is null)
    {
      return true;
    }

    return feeReferenceDateUtc.Date >= project.SocietyFormedEffectiveDate.Value.Date;
  }

  public static (int MyStayRo, int Vtp, int Society) Allocate(int feeBasis, bool postSociety) =>
    postSociety
      ? (Share(feeBasis, 60), Share(feeBasis, 20), Share(feeBasis, 20))
      : (Share(feeBasis, 60), Share(feeBasis, 40), 0);

  private static int Share(int amount, int percent) =>
    (int)Math.Round(amount * percent / 100m, MidpointRounding.AwayFromZero);
}