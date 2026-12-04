using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertiesController(MyStayRoDbContext db) : ControllerBase
{
  /// <summary>MYR-320 / MYR-321 — discovery list with optional filters.</summary>
  [AllowAnonymous]
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<PropertyDto>>> GetAll(
    [FromQuery] bool? availableOnly,
    [FromQuery] string? city,
    [FromQuery] Guid? projectId,
    [FromQuery] int? minRent,
    [FromQuery] int? maxRent,
    [FromQuery] string? furnishing,
    [FromQuery] string? unitType,
    [FromQuery] int? minSizeSqFt,
    [FromQuery] int? maxSizeSqFt,
    CancellationToken ct)
  {
    IQueryable<Data.Entities.PropertyUnit> query = db.Properties
      .AsNoTracking()
      .Include(p => p.Project)
      .Include(p => p.Building);

    if (availableOnly == true)
    {
      query = query.Where(p => p.ListingStatus == "Available");
    }

    if (!string.IsNullOrWhiteSpace(city))
    {
      var c = city.Trim();
      query = query.Where(p => p.Project != null && p.Project.City == c);
    }

    if (projectId is not null)
    {
      query = query.Where(p => p.ProjectId == projectId);
    }

    if (minRent is not null)
    {
      query = query.Where(p => p.ProposedRent >= minRent);
    }

    if (maxRent is not null)
    {
      query = query.Where(p => p.ProposedRent <= maxRent);
    }

    if (!string.IsNullOrWhiteSpace(furnishing))
    {
      var f = furnishing.Trim();
      query = query.Where(p => p.Furnishing == f);
    }

    if (!string.IsNullOrWhiteSpace(unitType))
    {
      var t = unitType.Trim();
      query = query.Where(p => p.UnitType == t);
    }

    if (minSizeSqFt is not null)
    {
      query = query.Where(p => p.SizeSqFt >= minSizeSqFt);
    }

    if (maxSizeSqFt is not null)
    {
      query = query.Where(p => p.SizeSqFt <= maxSizeSqFt);
    }

    var list = await query.OrderBy(p => p.ProposedRent).ToListAsync(ct);
    return Ok(list.Select(Map).ToList());
  }

  [AllowAnonymous]
  [HttpGet("{id:guid}")]
  public async Task<ActionResult<PropertyDiscoveryDetailDto>> GetById(Guid id, CancellationToken ct)
  {
    var item = await db.Properties
      .AsNoTracking()
      .Include(p => p.Project)
      .Include(p => p.Building)
      .FirstOrDefaultAsync(p => p.Id == id, ct);

    if (item is null || item.ListingStatus != "Available")
    {
      return NotFound();
    }

    return Ok(MapDiscovery(item));
  }

  private static PropertyDiscoveryDetailDto MapDiscovery(Data.Entities.PropertyUnit p) =>
    new(
      p.Id,
      p.ProjectId,
      p.Project?.Name ?? "—",
      p.Project?.City ?? "—",
      p.BuildingId,
      p.Building?.Name ?? "—",
      p.Building?.Wing,
      p.UnitCode,
      p.UnitType,
      p.SizeSqFt,
      p.Furnishing,
      p.ProposedRent,
      p.ListingStatus);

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
}