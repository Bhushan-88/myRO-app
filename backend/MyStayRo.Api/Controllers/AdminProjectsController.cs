using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-310 — Admin project maintenance (PROP-001).</summary>
[ApiController]
[Route("api/admin/projects")]
[Authorize(Roles = "admin")]
public class AdminProjectsController(MyStayRoDbContext db) : ControllerBase
{
  [HttpPost]
  public async Task<ActionResult<ProjectDetailDto>> Create([FromBody] UpsertProjectRequest body, CancellationToken ct)
  {
    var err = ValidateProject(body);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    var project = new Project
    {
      Id = Guid.NewGuid(),
      Name = body.Name.Trim(),
      City = body.City.Trim(),
      SocietyFormed = body.SocietyFormed,
      SocietyFormedEffectiveDate = body.SocietyFormed ? body.SocietyFormedEffectiveDate : null,
    };
    db.Projects.Add(project);
    await db.SaveChangesAsync(ct);

    return Ok(MapDetail(project, []));
  }

  [HttpPut("{id:guid}")]
  public async Task<ActionResult<ProjectDetailDto>> Update(
    Guid id,
    [FromBody] UpsertProjectRequest body,
    CancellationToken ct)
  {
    var err = ValidateProject(body);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id, ct);
    if (project is null)
    {
      return NotFound();
    }

    project.Name = body.Name.Trim();
    project.City = body.City.Trim();
    project.SocietyFormed = body.SocietyFormed;
    project.SocietyFormedEffectiveDate = body.SocietyFormed ? body.SocietyFormedEffectiveDate : null;
    await db.SaveChangesAsync(ct);

    var buildings = await LoadBuildingDtosAsync(id, ct);
    return Ok(MapDetail(project, buildings));
  }

  [HttpDelete("{id:guid}")]
  public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
  {
    var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == id, ct);
    if (project is null)
    {
      return NotFound();
    }

    if (await db.Properties.AsNoTracking().AnyAsync(p => p.ProjectId == id, ct))
    {
      return BadRequest(new { message = "Project has properties; remove or reassign inventory before delete." });
    }

    if (await db.RentBands.AsNoTracking().AnyAsync(b => b.ProjectId == id, ct))
    {
      return BadRequest(new { message = "Project has rent bands; delete bands first." });
    }

    var buildings = await db.Buildings.Where(b => b.ProjectId == id).ToListAsync(ct);
    db.Buildings.RemoveRange(buildings);
    db.Projects.Remove(project);
    await db.SaveChangesAsync(ct);
    return NoContent();
  }

  [HttpPost("{projectId:guid}/buildings")]
  public async Task<ActionResult<BuildingDto>> CreateBuilding(
    Guid projectId,
    [FromBody] UpsertBuildingRequest body,
    CancellationToken ct)
  {
    var err = AdminBuildingsController.ValidateBuilding(body);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    if (!await db.Projects.AsNoTracking().AnyAsync(p => p.Id == projectId, ct))
    {
      return NotFound();
    }

    if (await AdminBuildingsController.DuplicateBuildingNameAsync(db, projectId, body.Name.Trim(), null, ct))
    {
      return BadRequest(new { message = "A building with this name already exists in the project." });
    }

    var building = new Building
    {
      Id = Guid.NewGuid(),
      ProjectId = projectId,
      Name = body.Name.Trim(),
      Wing = AdminBuildingsController.TrimOrNull(body.Wing),
    };
    db.Buildings.Add(building);
    await db.SaveChangesAsync(ct);

    return Ok(new BuildingDto(building.Id, building.Name, building.Wing));
  }

  internal static string? ValidateProject(UpsertProjectRequest body)
  {
    if (string.IsNullOrWhiteSpace(body.Name) || string.IsNullOrWhiteSpace(body.City))
    {
      return "Project name and city are required.";
    }

    if (body.SocietyFormed && body.SocietyFormedEffectiveDate is null)
    {
      return "Society formed effective date is required when society is marked formed.";
    }

    return null;
  }

  private async Task<IReadOnlyList<BuildingDto>> LoadBuildingDtosAsync(Guid projectId, CancellationToken ct) =>
    await db.Buildings.AsNoTracking()
      .Where(b => b.ProjectId == projectId)
      .OrderBy(b => b.Name)
      .Select(b => new BuildingDto(b.Id, b.Name, b.Wing))
      .ToListAsync(ct);

  private static ProjectDetailDto MapDetail(Project project, IReadOnlyList<BuildingDto> buildings) =>
    new(
      project.Id,
      project.Name,
      project.City,
      project.SocietyFormed,
      project.SocietyFormedEffectiveDate,
      buildings);
}