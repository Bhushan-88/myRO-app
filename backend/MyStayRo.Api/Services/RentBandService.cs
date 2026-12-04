using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace MyStayRo.Api.Services;

public static class RentBandService
{
  public static async Task<RentBand?> FindMatchingBandAsync(
    MyStayRoDbContext db,
    Guid projectId,
    string unitType,
    int sizeSqFt,
    string furnishing,
    CancellationToken ct)
  {
    var bands = await db.RentBands.AsNoTracking()
      .Where(b => b.ProjectId == projectId)
      .ToListAsync(ct);

    if (bands.Count == 0)
    {
      return null;
    }

    var matches = bands.Where(b => Applies(b, unitType, sizeSqFt, furnishing)).ToList();
    if (matches.Count == 0)
    {
      return null;
    }

    return matches
      .OrderByDescending(SpecificityScore)
      .ThenBy(b => b.MinRent)
      .First();
  }

  public static async Task<(bool Ok, string? Message)> ValidateProposedRentAsync(
    MyStayRoDbContext db,
    Guid projectId,
    string unitType,
    int sizeSqFt,
    string furnishing,
    int proposedRent,
    CancellationToken ct)
  {
    var anyForProject = await db.RentBands.AsNoTracking().AnyAsync(b => b.ProjectId == projectId, ct);
    if (!anyForProject)
    {
      return (true, null);
    }

    var band = await FindMatchingBandAsync(db, projectId, unitType, sizeSqFt, furnishing, ct);
    if (band is null)
    {
      return (false, "No rent band is configured for this unit profile in the selected project.");
    }

    if (proposedRent < band.MinRent || proposedRent > band.MaxRent)
    {
      return (
        false,
        $"Proposed rent must be between ₹{band.MinRent:N0} and ₹{band.MaxRent:N0} for the applicable rent band.");
    }

    return (true, null);
  }

  private static bool Applies(RentBand band, string unitType, int sizeSqFt, string furnishing)
  {
    if (band.UnitType is not null && !string.Equals(band.UnitType, unitType, StringComparison.OrdinalIgnoreCase))
    {
      return false;
    }

    if (band.Furnishing is not null &&
        !string.Equals(band.Furnishing, furnishing, StringComparison.OrdinalIgnoreCase))
    {
      return false;
    }

    if (band.MinSizeSqFt is not null && sizeSqFt < band.MinSizeSqFt)
    {
      return false;
    }

    if (band.MaxSizeSqFt is not null && sizeSqFt > band.MaxSizeSqFt)
    {
      return false;
    }

    return true;
  }

  private static int SpecificityScore(RentBand band)
  {
    var score = 0;
    if (band.UnitType is not null)
    {
      score += 4;
    }

    if (band.Furnishing is not null)
    {
      score += 2;
    }

    if (band.MinSizeSqFt is not null || band.MaxSizeSqFt is not null)
    {
      score += 1;
    }

    return score;
  }
}