using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

/// <summary>
/// MYR-123 — Provision invitation-only and operational accounts (D-001).
/// </summary>
[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "admin")]
public class AdminUsersController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<AdminUserDto>>> List(CancellationToken ct)
  {
    var users = await db.Users.AsNoTracking()
      .OrderBy(u => u.Role)
      .ThenBy(u => u.Email)
      .Select(u => new AdminUserDto(u.Id, u.Email, u.FullName, u.Role, u.Phone, u.IsActive, u.CreatedAtUtc))
      .ToListAsync(ct);
    return Ok(users);
  }

  [HttpPost]
  public async Task<ActionResult<AdminUserDto>> Create([FromBody] CreateAdminUserRequest body, CancellationToken ct)
  {
    var role = body.Role.Trim().ToLowerInvariant();
    var allowed = AccountPolicy.InviteOnlyRoles.Union(AccountPolicy.SelfRegisterRoles).ToHashSet();
    if (!allowed.Contains(role))
    {
      return BadRequest(new { message = "Invalid role." });
    }

    if (body.Password.Length < 8)
    {
      return BadRequest(new { message = "Password must be at least 8 characters." });
    }

    var email = body.Email.Trim().ToLowerInvariant();
    if (await db.Users.AnyAsync(u => u.Email == email, ct))
    {
      return Conflict(new { message = "Email already in use." });
    }

    var user = new AppUser
    {
      Id = Guid.NewGuid(),
      Email = email,
      FullName = body.FullName.Trim(),
      Phone = body.Phone?.Trim(),
      Role = role,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(body.Password),
      IsActive = true,
      CreatedAtUtc = DateTime.UtcNow,
    };
    db.Users.Add(user);
    await db.SaveChangesAsync(ct);

    var dto = new AdminUserDto(user.Id, user.Email, user.FullName, user.Role, user.Phone, user.IsActive, user.CreatedAtUtc);
    return CreatedAtAction(nameof(List), new { id = user.Id }, dto);
  }
}