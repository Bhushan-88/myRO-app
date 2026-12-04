using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-142 — Owner property create/edit; MYR-006 consent gate on submit.</summary>
[ApiController]
[Route("api/owner/properties")]
[Authorize(Roles = "owner")]
public class OwnerPropertiesController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<PropertyDto>>> List(CancellationToken ct)
  {
    var ownerId = GetUserId();
    var list = await db.Properties.AsNoTracking()
      .Include(p => p.Project)
      .Include(p => p.Building)
      .Where(p => p.OwnerUserId == ownerId)
      .OrderByDescending(p => p.UpdatedAtUtc)
      .ToListAsync(ct);
    return Ok(list.Select(MapSummary).ToList());
  }

  [HttpGet("consent-status")]
  public async Task<ActionResult> ConsentStatus(CancellationToken ct)
  {
    var ownerId = GetUserId();
    var active = await OwnerConsentGuard.HasActiveConsentAsync(db, ownerId, ct);
    return Ok(new { hasActiveConsent = active });
  }

  [HttpGet("{id:guid}")]
  public async Task<ActionResult<PropertyDetailDto>> Get(Guid id, CancellationToken ct)
  {
    var ownerId = GetUserId();
    var p = await LoadOwnedAsync(id, ownerId, ct);
    return p is null ? NotFound() : Ok(MapDetail(p));
  }

  [HttpPost]
  public async Task<ActionResult<PropertyDetailDto>> Create([FromBody] UpsertPropertyRequest body, CancellationToken ct)
  {
    var ownerId = GetUserId();
    if (!await OwnerConsentGuard.HasActiveConsentAsync(db, ownerId, ct))
    {
      return StatusCode(403, new { message = OwnerConsentGuard.ConsentRequiredMessage });
    }

    if (!await ValidProjectBuildingAsync(body.ProjectId, body.BuildingId, ct))
    {
      return BadRequest(new { message = "Invalid project or building." });
    }

    var rentCheck = await RentBandService.ValidateProposedRentAsync(
      db,
      body.ProjectId,
      body.UnitType,
      body.SizeSqFt,
      body.Furnishing,
      body.ProposedRent,
      ct);
    if (!rentCheck.Ok)
    {
      return BadRequest(new { message = rentCheck.Message });
    }

    var property = new PropertyUnit
    {
      Id = Guid.NewGuid(),
      ProjectId = body.ProjectId,
      BuildingId = body.BuildingId,
      OwnerUserId = ownerId,
      UnitCode = body.UnitCode.Trim(),
      UnitType = body.UnitType.Trim(),
      SizeSqFt = body.SizeSqFt,
      Furnishing = body.Furnishing.Trim(),
      ProposedRent = body.ProposedRent,
      ListingStatus = "Draft",
      UpdatedAtUtc = DateTime.UtcNow,
    };
    db.Properties.Add(property);
    await db.SaveChangesAsync(ct);

    await db.Entry(property).Reference(x => x.Project).LoadAsync(ct);
    await db.Entry(property).Reference(x => x.Building).LoadAsync(ct);
    return CreatedAtAction(nameof(Get), new { id = property.Id }, MapDetail(property));
  }

  [HttpPut("{id:guid}")]
  public async Task<ActionResult<PropertyDetailDto>> Update(
    Guid id,
    [FromBody] UpsertPropertyRequest body,
    CancellationToken ct)
  {
    var ownerId = GetUserId();
    var property = await db.Properties
      .Include(p => p.Project)
      .Include(p => p.Building)
      .FirstOrDefaultAsync(p => p.Id == id && p.OwnerUserId == ownerId, ct);
    if (property is null)
    {
      return NotFound();
    }

    if (property.ListingStatus is "Available" or "Occupied" or "In Leasing Process")
    {
      return BadRequest(new { message = "Listing cannot be edited in its current status." });
    }

    if (!await ValidProjectBuildingAsync(body.ProjectId, body.BuildingId, ct))
    {
      return BadRequest(new { message = "Invalid project or building." });
    }

    var rentCheck = await RentBandService.ValidateProposedRentAsync(
      db,
      body.ProjectId,
      body.UnitType,
      body.SizeSqFt,
      body.Furnishing,
      body.ProposedRent,
      ct);
    if (!rentCheck.Ok)
    {
      return BadRequest(new { message = rentCheck.Message });
    }

    property.ProjectId = body.ProjectId;
    property.BuildingId = body.BuildingId;
    property.UnitCode = body.UnitCode.Trim();
    property.UnitType = body.UnitType.Trim();
    property.SizeSqFt = body.SizeSqFt;
    property.Furnishing = body.Furnishing.Trim();
    property.ProposedRent = body.ProposedRent;
    property.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(MapDetail(property));
  }

  [HttpPost("{id:guid}/submit")]
  public async Task<ActionResult<PropertyDetailDto>> SubmitForVerification(Guid id, CancellationToken ct)
  {
    var ownerId = GetUserId();
    if (!await OwnerConsentGuard.HasActiveConsentAsync(db, ownerId, ct))
    {
      return StatusCode(403, new { message = OwnerConsentGuard.ConsentRequiredMessage });
    }

    var property = await db.Properties
      .Include(p => p.Project)
      .Include(p => p.Building)
      .FirstOrDefaultAsync(p => p.Id == id && p.OwnerUserId == ownerId, ct);
    if (property is null)
    {
      return NotFound();
    }

    if (property.ListingStatus is not ("Draft" or "Changes Required"))
    {
      return BadRequest(new { message = "Only draft or changes-required listings can be submitted." });
    }

    property.ListingStatus = "Pending Verification";
    property.VerificationRemarks = null;
    property.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(MapDetail(property));
  }

  private Guid GetUserId()
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      throw new UnauthorizedAccessException();
    }

    return userId;
  }

  private async Task<PropertyUnit?> LoadOwnedAsync(Guid id, Guid ownerId, CancellationToken ct) =>
    await db.Properties.AsNoTracking()
      .Include(p => p.Project)
      .Include(p => p.Building)
      .FirstOrDefaultAsync(p => p.Id == id && p.OwnerUserId == ownerId, ct);

  private async Task<bool> ValidProjectBuildingAsync(Guid projectId, Guid buildingId, CancellationToken ct) =>
    await db.Buildings.AsNoTracking()
      .AnyAsync(b => b.Id == buildingId && b.ProjectId == projectId, ct);

  private static PropertyDto MapSummary(PropertyUnit p) => new(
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

  private static PropertyDetailDto MapDetail(PropertyUnit p) => new(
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
    p.VerificationRemarks);
}