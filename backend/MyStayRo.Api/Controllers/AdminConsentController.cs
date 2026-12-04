using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-124 — Owner onboarding and consent queue.</summary>
[ApiController]
[Route("api/admin/consent")]
[Authorize(Roles = "admin")]
public class AdminConsentController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<OwnerConsentDto>>> Queue(CancellationToken ct)
  {
    var list = await db.OwnerConsents.AsNoTracking()
      .Include(c => c.Owner)
      .OrderByDescending(c => c.UpdatedAtUtc)
      .ToListAsync(ct);

    return Ok(list.Select(c => new OwnerConsentDto(
      c.Id,
      c.OwnerUserId,
      c.Owner?.FullName ?? "—",
      c.Owner?.Email ?? "—",
      c.Status,
      c.ConsentVersion,
      c.Purpose,
      c.ConsentedAtUtc,
      c.WithdrawalRequestedAtUtc,
      c.AdminRemarks)).ToList());
  }

  [HttpPost("{id:guid}/review")]
  public async Task<ActionResult<OwnerConsentDto>> Review(
    Guid id,
    [FromBody] ConsentReviewRequest body,
    CancellationToken ct)
  {
    var consent = await db.OwnerConsents.Include(c => c.Owner).FirstOrDefaultAsync(c => c.Id == id, ct);
    if (consent is null)
    {
      return NotFound();
    }

    var decision = body.Decision.Trim().ToLowerInvariant();
    if (consent.Status is not "WithdrawalRequested")
    {
      return BadRequest(new { message = "Only withdrawal requests can be reviewed." });
    }

    consent.Status = decision switch
    {
      "approve" => "Withdrawn",
      "reject" => "Active",
      _ => consent.Status,
    };
    consent.AdminRemarks = body.Remarks;
    consent.UpdatedAtUtc = DateTime.UtcNow;
    if (decision is "reject")
    {
      consent.WithdrawalRequestedAtUtc = null;
    }

    await db.SaveChangesAsync(ct);

    return Ok(new OwnerConsentDto(
      consent.Id,
      consent.OwnerUserId,
      consent.Owner?.FullName ?? "—",
      consent.Owner?.Email ?? "—",
      consent.Status,
      consent.ConsentVersion,
      consent.Purpose,
      consent.ConsentedAtUtc,
      consent.WithdrawalRequestedAtUtc,
      consent.AdminRemarks));
  }
}