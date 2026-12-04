using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;

namespace MyStayRo.Api.Services;

/// <summary>OWN-002 — managed listing requires active owner consent.</summary>
public static class OwnerConsentGuard
{
  public static async Task<bool> HasActiveConsentAsync(MyStayRoDbContext db, Guid ownerUserId, CancellationToken ct) =>
    await db.OwnerConsents.AsNoTracking()
      .AnyAsync(c => c.OwnerUserId == ownerUserId && c.Status == "Active", ct);

  public const string ConsentRequiredMessage =
    "Active managed-leasing consent is required before creating or submitting a listing (OWN-002 / MYR-006).";
}