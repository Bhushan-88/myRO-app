using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AccountController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet("profile")]
  public async Task<ActionResult<ProfileDto>> GetProfile(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId && u.IsActive, ct);
    if (user is null)
    {
      return NotFound();
    }

    return Ok(new ProfileDto(
      user.Id,
      user.Email,
      user.FullName,
      user.Role,
      user.Phone,
      user.CreatedAtUtc));
  }
}