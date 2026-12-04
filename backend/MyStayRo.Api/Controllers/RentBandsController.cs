using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/rent-bands")]
[Authorize]
public class RentBandsController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<RentBandDto>>> List(
    [FromQuery] Guid? projectId,
    CancellationToken ct)
  {
    var query = db.RentBands.AsNoTracking().Include(b => b.Project).AsQueryable();
    if (projectId is not null)
    {
      query = query.Where(b => b.ProjectId == projectId);
    }

    var list = await query.OrderBy(b => b.Project!.Name).ThenBy(b => b.MinRent).ToListAsync(ct);
    return Ok(list.Select(ToDto).ToList());
  }

  [HttpPost("lookup")]
  public async Task<ActionResult<RentBandLookupResult>> Lookup(
    [FromBody] RentBandLookupRequest body,
    CancellationToken ct)
  {
    var configured = await db.RentBands.AsNoTracking().AnyAsync(b => b.ProjectId == body.ProjectId, ct);
    var band = await RentBandService.FindMatchingBandAsync(
      db,
      body.ProjectId,
      body.UnitType.Trim(),
      body.SizeSqFt,
      body.Furnishing.Trim(),
      ct);

    var within = band is null || body.ProposedRent is null
      ? (bool?)null
      : body.ProposedRent >= band.MinRent && body.ProposedRent <= band.MaxRent;

    return Ok(new RentBandLookupResult(
      configured,
      band is not null,
      band?.MinRent,
      band?.MaxRent,
      band?.Label ?? band?.UnitType,
      within ?? false));
  }

  private static RentBandDto ToDto(RentBand b) =>
    new(
      b.Id,
      b.ProjectId,
      b.Project?.Name ?? "—",
      b.Label,
      b.UnitType,
      b.MinSizeSqFt,
      b.MaxSizeSqFt,
      b.Furnishing,
      b.MinRent,
      b.MaxRent,
      b.UpdatedAtUtc);
}

[ApiController]
[Route("api/admin/rent-bands")]
[Authorize(Roles = "admin")]
public class AdminRentBandsController(MyStayRoDbContext db) : ControllerBase
{
  [HttpPost]
  public async Task<ActionResult<RentBandDto>> Create([FromBody] UpsertRentBandRequest body, CancellationToken ct)
  {
    var err = await ValidateAsync(body, null, ct);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    var entity = new RentBand
    {
      Id = Guid.NewGuid(),
      ProjectId = body.ProjectId,
      Label = TrimOrNull(body.Label),
      UnitType = TrimOrNull(body.UnitType),
      MinSizeSqFt = body.MinSizeSqFt,
      MaxSizeSqFt = body.MaxSizeSqFt,
      Furnishing = TrimOrNull(body.Furnishing),
      MinRent = body.MinRent,
      MaxRent = body.MaxRent,
      UpdatedAtUtc = DateTime.UtcNow,
    };
    db.RentBands.Add(entity);
    await db.SaveChangesAsync(ct);

    var loaded = await db.RentBands.AsNoTracking().Include(b => b.Project).FirstAsync(b => b.Id == entity.Id, ct);
    return Ok(ToAdminDto(loaded));
  }

  [HttpPut("{id:guid}")]
  public async Task<ActionResult<RentBandDto>> Update(
    Guid id,
    [FromBody] UpsertRentBandRequest body,
    CancellationToken ct)
  {
    var entity = await db.RentBands.FirstOrDefaultAsync(b => b.Id == id, ct);
    if (entity is null)
    {
      return NotFound();
    }

    var err = await ValidateAsync(body, id, ct);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    entity.ProjectId = body.ProjectId;
    entity.Label = TrimOrNull(body.Label);
    entity.UnitType = TrimOrNull(body.UnitType);
    entity.MinSizeSqFt = body.MinSizeSqFt;
    entity.MaxSizeSqFt = body.MaxSizeSqFt;
    entity.Furnishing = TrimOrNull(body.Furnishing);
    entity.MinRent = body.MinRent;
    entity.MaxRent = body.MaxRent;
    entity.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    var loaded = await db.RentBands.AsNoTracking().Include(b => b.Project).FirstAsync(b => b.Id == entity.Id, ct);
    return Ok(ToAdminDto(loaded));
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
  {
    var entity = await db.RentBands.FirstOrDefaultAsync(b => b.Id == id, ct);
    if (entity is null)
    {
      return NotFound();
    }

    db.RentBands.Remove(entity);
    await db.SaveChangesAsync(ct);
    return NoContent();
  }

  private async Task<string?> ValidateAsync(UpsertRentBandRequest body, Guid? excludeId, CancellationToken ct)
  {
    if (body.MinRent < 0 || body.MaxRent < 0 || body.MinRent > body.MaxRent)
    {
      return "Min rent must be less than or equal to max rent.";
    }

    if (body.MinSizeSqFt is not null && body.MaxSizeSqFt is not null && body.MinSizeSqFt > body.MaxSizeSqFt)
    {
      return "Min size must be less than or equal to max size.";
    }

    var projectExists = await db.Projects.AsNoTracking().AnyAsync(p => p.Id == body.ProjectId, ct);
    if (!projectExists)
    {
      return "Project not found.";
    }

    return null;
  }

  private static string? TrimOrNull(string? value) =>
    string.IsNullOrWhiteSpace(value) ? null : value.Trim();

  private static RentBandDto ToAdminDto(RentBand b) =>
    new(
      b.Id,
      b.ProjectId,
      b.Project?.Name ?? "—",
      b.Label,
      b.UnitType,
      b.MinSizeSqFt,
      b.MaxSizeSqFt,
      b.Furnishing,
      b.MinRent,
      b.MaxRent,
      b.UpdatedAtUtc);
}