using MyStayRo.Api.Services;

namespace MyStayRo.Api.Tests;

/// <summary>MYR-510 — 90/60/30 renewal milestones.</summary>
public class RenewalMilestoneHelperTests
{
  [Theory]
  [InlineData(95, null)]
  [InlineData(90, 90)]
  [InlineData(75, 90)]
  [InlineData(60, 60)]
  [InlineData(45, 60)]
  [InlineData(30, 30)]
  [InlineData(10, 30)]
  [InlineData(0, 30)]
  [InlineData(-1, null)]
  public void CurrentMilestone_MapsDaysUntilEnd(int days, int? expected)
  {
    Assert.Equal(expected, RenewalMilestoneHelper.CurrentMilestone(days));
  }

  [Fact]
  public void IsInRenewalWindow_Within90Days()
  {
    Assert.True(RenewalMilestoneHelper.IsInRenewalWindow(90));
    Assert.True(RenewalMilestoneHelper.IsInRenewalWindow(0));
    Assert.False(RenewalMilestoneHelper.IsInRenewalWindow(91));
    Assert.False(RenewalMilestoneHelper.IsInRenewalWindow(-1));
  }
}