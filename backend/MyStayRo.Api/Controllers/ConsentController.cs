using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsentController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet("text")]
  [AllowAnonymous]
  public ActionResult<ConsentTextDto> GetCurrentText() =>
    Ok(new ConsentTextDto(
      ConsentPolicy.CurrentVersion,
      ConsentPolicy.EffectiveDate,
      ConsentPolicy.Purpose,
      ConsentPolicy.ConsentText));

  [Authorize(Roles = "owner")]
  [HttpGet("me")]
  public async Task<ActionResult<OwnerConsentDto>> GetMine(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var consent = await GetOrCreatePendingAsync(userId, ct);
    var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
    return Ok(Map(consent, user));
  }

  [Authorize(Roles = "owner")]
  [HttpPost("record")]
  public async Task<ActionResult<OwnerConsentDto>> Record([FromBody] RecordConsentRequest body, CancellationToken ct)
  {
    if (!body.Accepted)
    {
      return BadRequest(new { message = "Consent must be accepted to participate." });
    }

    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var version = body.Version?.Trim() ?? ConsentPolicy.CurrentVersion;
    if (version != ConsentPolicy.CurrentVersion)
    {
      return BadRequest(new { message = "Consent text has been updated. Please review the current version." });
    }

    var consent = await db.OwnerConsents
      .FirstOrDefaultAsync(c => c.OwnerUserId == userId, ct);

    if (consent is null)
    {
      consent = new OwnerConsent
      {
        Id = Guid.NewGuid(),
        OwnerUserId = userId,
        Status = "Pending",
        ConsentVersion = ConsentPolicy.CurrentVersion,
        Purpose = ConsentPolicy.Purpose,
        CreatedAtUtc = DateTime.UtcNow,
        UpdatedAtUtc = DateTime.UtcNow,
      };
      db.OwnerConsents.Add(consent);
    }

    if (consent.Status is "Active")
    {
      return Conflict(new { message = "Consent already active." });
    }

    if (consent.Status is "WithdrawalRequested")
    {
      return Conflict(new { message = "Withdrawal in progress — await admin review." });
    }

    consent.Status = "Active";
    consent.ConsentVersion = ConsentPolicy.CurrentVersion;
    consent.Purpose = ConsentPolicy.Purpose;
    consent.ConsentTextSnapshot = ConsentPolicy.ConsentText;
    consent.ConsentedAtUtc = DateTime.UtcNow;
    consent.WithdrawalRequestedAtUtc = null;
    consent.AdminRemarks = null;
    consent.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
    return Ok(Map(consent, user));
  }

  [Authorize(Roles = "owner")]
  [HttpPost("withdraw")]
  public async Task<ActionResult<OwnerConsentDto>> RequestWithdrawal(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var consent = await db.OwnerConsents.FirstOrDefaultAsync(c => c.OwnerUserId == userId, ct);
    if (consent is null || consent.Status is not "Active")
    {
      return BadRequest(new { message = "No active managed-leasing consent to withdraw." });
    }

    consent.Status = "WithdrawalRequested";
    consent.WithdrawalRequestedAtUtc = DateTime.UtcNow;
    consent.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
    return Ok(Map(consent, user));
  }

  private async Task<OwnerConsent> GetOrCreatePendingAsync(Guid userId, CancellationToken ct)
  {
    var consent = await db.OwnerConsents.FirstOrDefaultAsync(c => c.OwnerUserId == userId, ct);
    if (consent is not null)
    {
      return consent;
    }

    consent = new OwnerConsent
    {
      Id = Guid.NewGuid(),
      OwnerUserId = userId,
      Status = "Pending",
      ConsentVersion = ConsentPolicy.CurrentVersion,
      Purpose = ConsentPolicy.Purpose,
      CreatedAtUtc = DateTime.UtcNow,
      UpdatedAtUtc = DateTime.UtcNow,
    };
    db.OwnerConsents.Add(consent);
    await db.SaveChangesAsync(ct);
    return consent;
  }

  private static OwnerConsentDto Map(OwnerConsent c, AppUser user) => new(
    c.Id,
    c.OwnerUserId,
    user.FullName,
    user.Email,
    c.Status,
    c.ConsentVersion,
    c.Purpose,
    c.ConsentedAtUtc,
    c.WithdrawalRequestedAtUtc,
    c.AdminRemarks);
}