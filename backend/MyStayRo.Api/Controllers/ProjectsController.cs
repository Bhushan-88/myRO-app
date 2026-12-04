using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<ProjectDto>>> List(CancellationToken ct)
  {
    var projects = await db.Projects.AsNoTracking().ToListAsync(ct);
    var buildingCounts = await db.Buildings.AsNoTracking()
      .GroupBy(b => b.ProjectId)
      .Select(g => new { g.Key, Count = g.Count() })
      .ToDictionaryAsync(x => x.Key, x => x.Count, ct);
    var propertyCounts = await db.Properties.AsNoTracking()
      .GroupBy(p => p.ProjectId)
      .Select(g => new { g.Key, Count = g.Count() })
      .ToDictionaryAsync(x => x.Key, x => x.Count, ct);

    var result = projects.Select(p => new ProjectDto(
      p.Id,
      p.Name,
      p.City,
      buildingCounts.GetValueOrDefault(p.Id),
      propertyCounts.GetValueOrDefault(p.Id),
      p.SocietyFormed)).ToList();

    return Ok(result);
  }

  [HttpGet("{id:guid}/buildings")]
  public async Task<ActionResult<IReadOnlyList<BuildingDto>>> Buildings(Guid id, CancellationToken ct)
  {
    var exists = await db.Projects.AsNoTracking().AnyAsync(p => p.Id == id, ct);
    if (!exists)
    {
      return NotFound();
    }

    var buildings = await db.Buildings.AsNoTracking()
      .Where(b => b.ProjectId == id)
      .Select(b => new BuildingDto(b.Id, b.Name, b.Wing))
      .ToListAsync(ct);
    return Ok(buildings);
  }

  [HttpGet("{id:guid}")]
  public async Task<ActionResult<ProjectDetailDto>> Get(Guid id, CancellationToken ct)
  {
    var project = await db.Projects.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
    if (project is null)
    {
      return NotFound();
    }

    var buildings = await db.Buildings.AsNoTracking()
      .Where(b => b.ProjectId == id)
      .Select(b => new BuildingDto(b.Id, b.Name, b.Wing))
      .ToListAsync(ct);

    return Ok(new ProjectDetailDto(
      project.Id,
      project.Name,
      project.City,
      project.SocietyFormed,
      project.SocietyFormedEffectiveDate,
      buildings));
  }
}