using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/admin/properties")]
[Authorize(Roles = "admin")]
public class AdminPropertiesController(MyStayRoDbContext db) : ControllerBase
{
  private static readonly HashSet<string> VerifiableStatuses = new(StringComparer.Ordinal)
  {
    "Pending Verification",
    "Changes Required",
  };

  [HttpGet("verification-queue")]
  public async Task<ActionResult<IReadOnlyList<PropertyDto>>> VerificationQueue(CancellationToken ct)
  {
    var items = await db.Properties
      .AsNoTracking()
      .Include(p => p.Project)
      .Include(p => p.Building)
      .Where(p => VerifiableStatuses.Contains(p.ListingStatus))
      .OrderBy(p => p.UpdatedAtUtc)
      .ToListAsync(ct);
    return Ok(items.Select(Map).ToList());
  }

  [HttpGet("{id:guid}")]
  public async Task<ActionResult<PropertyVerificationDetailDto>> Get(Guid id, CancellationToken ct)
  {
    var property = await db.Properties
      .AsNoTracking()
      .Include(p => p.Project)
      .Include(p => p.Building)
      .Include(p => p.Owner)
      .FirstOrDefaultAsync(p => p.Id == id, ct);

    if (property is null)
    {
      return NotFound();
    }

    var consent = property.OwnerUserId.HasValue
      && await OwnerConsentGuard.HasActiveConsentAsync(db, property.OwnerUserId.Value, ct);

    return Ok(MapVerificationDetail(property, consent));
  }

  [HttpPost("{id:guid}/verification")]
  public async Task<ActionResult<PropertyDto>> Decide(
    Guid id,
    [FromBody] VerificationDecisionRequest body,
    CancellationToken ct)
  {
    var property = await db.Properties
      .Include(p => p.Project)
      .Include(p => p.Building)
      .FirstOrDefaultAsync(p => p.Id == id, ct);
    if (property is null)
    {
      return NotFound();
    }

    if (!VerifiableStatuses.Contains(property.ListingStatus))
    {
      return BadRequest(new { message = "Listing is not in the verification queue." });
    }

    var decision = body.Decision.Trim().ToLowerInvariant();
    if (decision is not ("approve" or "reject"))
    {
      return BadRequest(new { message = "Decision must be approve or reject." });
    }

    if (decision is "reject" && string.IsNullOrWhiteSpace(body.Remarks))
    {
      return BadRequest(new { message = "Remarks are required when requesting changes." });
    }

    if (decision is "approve"
        && property.OwnerUserId.HasValue
        && !await OwnerConsentGuard.HasActiveConsentAsync(db, property.OwnerUserId.Value, ct))
    {
      return BadRequest(new
      {
        message = "Cannot publish: owner does not have active managed-leasing consent (OWN-002).",
      });
    }

    property.ListingStatus = decision switch
    {
      "approve" => "Available",
      "reject" => "Changes Required",
      _ => property.ListingStatus,
    };
    property.VerificationRemarks = string.IsNullOrWhiteSpace(body.Remarks) ? null : body.Remarks.Trim();
    property.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(Map(property));
  }

  private static PropertyDto Map(Data.Entities.PropertyUnit p) => new(
    p.Id,
    p.Project?.Name ?? "—",
    p.Building?.Name ?? "—",
    p.UnitCode,
    p.UnitType,
    p.SizeSqFt,
    p.Furnishing,
    p.ProposedRent,
    p.ListingStatus,
    p.VerificationRemarks);

  private static PropertyVerificationDetailDto MapVerificationDetail(Data.Entities.PropertyUnit p, bool ownerConsent) =>
    new(
      p.Id,
      p.ProjectId,
      p.Project?.Name ?? "—",
      p.BuildingId,
      p.Building?.Name ?? "—",
      p.UnitCode,
      p.UnitType,
      p.SizeSqFt,
      p.Furnishing,
      p.ProposedRent,
      p.ListingStatus,
      p.VerificationRemarks,
      p.UpdatedAtUtc,
      p.OwnerUserId,
      p.Owner?.FullName,
      p.Owner?.Email,
      ownerConsent);
}