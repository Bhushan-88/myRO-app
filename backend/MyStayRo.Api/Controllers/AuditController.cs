using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-136 — operational activity derived from domain records.</summary>
[ApiController]
[Route("api/admin/audit")]
[Authorize(Roles = "admin")]
public class AuditController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet("activity")]
  public async Task<ActionResult<IReadOnlyList<ActivityEventDto>>> Activity(
    [FromQuery] int limit = 50,
    CancellationToken ct = default) =>
    Ok(await ActivityFeedBuilder.BuildAsync(db, limit, ct));
}