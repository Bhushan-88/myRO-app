using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-311 — Admin building/wing maintenance (PROP-002).</summary>
[ApiController]
[Route("api/admin/buildings")]
[Authorize(Roles = "admin")]
public class AdminBuildingsController(MyStayRoDbContext db) : ControllerBase
{
  [HttpPut("{id:guid}")]
  public async Task<ActionResult<BuildingDto>> Update(Guid id, [FromBody] UpsertBuildingRequest body, CancellationToken ct)
  {
    var err = ValidateBuilding(body);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    var building = await db.Buildings.FirstOrDefaultAsync(b => b.Id == id, ct);
    if (building is null)
    {
      return NotFound();
    }

    if (await DuplicateBuildingNameAsync(db, building.ProjectId, body.Name.Trim(), id, ct))
    {
      return BadRequest(new { message = "A building with this name already exists in the project." });
    }

    building.Name = body.Name.Trim();
    building.Wing = TrimOrNull(body.Wing);
    await db.SaveChangesAsync(ct);

    return Ok(new BuildingDto(building.Id, building.Name, building.Wing));
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
  {
    var building = await db.Buildings.FirstOrDefaultAsync(b => b.Id == id, ct);
    if (building is null)
    {
      return NotFound();
    }

    if (await db.Properties.AsNoTracking().AnyAsync(p => p.BuildingId == id, ct))
    {
      return BadRequest(new { message = "Building has linked properties; reassign or remove units first." });
    }

    db.Buildings.Remove(building);
    await db.SaveChangesAsync(ct);
    return NoContent();
  }

  internal static string? ValidateBuilding(UpsertBuildingRequest body) =>
    string.IsNullOrWhiteSpace(body.Name) ? "Building name is required." : null;

  internal static string? TrimOrNull(string? value) =>
    string.IsNullOrWhiteSpace(value) ? null : value.Trim();

  internal static async Task<bool> DuplicateBuildingNameAsync(
    MyStayRoDbContext db,
    Guid projectId,
    string name,
    Guid? excludeId,
    CancellationToken ct)
  {
    var query = db.Buildings.AsNoTracking().Where(b => b.ProjectId == projectId && b.Name == name);
    if (excludeId is not null)
    {
      query = query.Where(b => b.Id != excludeId);
    }

    return await query.AnyAsync(ct);
  }
}