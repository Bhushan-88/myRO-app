using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/leasing-progress")]
[Authorize(Roles = "tenant")]
public class LeasingProgressController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<TenantLeasingProgressDto>>> List(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var list = await LeasingProgressBuilder.ForTenantAsync(db, userId, ct);
    return Ok(list);
  }
}