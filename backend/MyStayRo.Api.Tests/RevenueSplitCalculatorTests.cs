using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Tests;

/// <summary>MYR-511 — revenue split before/after society formation.</summary>
public class RevenueSplitCalculatorTests
{
  [Fact]
  public void PreSociety_Uses60_40()
  {
    var project = new Project { Id = Guid.NewGuid(), Name = "P", City = "C", SocietyFormed = false };
    Assert.False(RevenueSplitCalculator.UsesPostSocietySplit(project, DateTime.UtcNow));

    var split = RevenueSplitCalculator.Allocate(25_000, postSociety: false);
    Assert.Equal(15_000, split.MyStayRo);
    Assert.Equal(10_000, split.Vtp);
    Assert.Equal(0, split.Society);
  }

  [Fact]
  public void PostSociety_Uses60_20_20_AfterEffectiveDate()
  {
    var effective = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc);
    var project = new Project
    {
      Id = Guid.NewGuid(),
      Name = "P",
      City = "C",
      SocietyFormed = true,
      SocietyFormedEffectiveDate = effective,
    };

    Assert.False(RevenueSplitCalculator.UsesPostSocietySplit(project, effective.AddDays(-1)));
    Assert.True(RevenueSplitCalculator.UsesPostSocietySplit(project, effective));

    var split = RevenueSplitCalculator.Allocate(25_000, postSociety: true);
    Assert.Equal(15_000, split.MyStayRo);
    Assert.Equal(5_000, split.Vtp);
    Assert.Equal(5_000, split.Society);
  }
}