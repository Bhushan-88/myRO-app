using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-134 / RENT-004–006 — renewal milestones and outcomes.</summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RenewalsController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet("outcomes")]
  public ActionResult<IReadOnlyList<string>> Outcomes() => Ok(RenewalOutcomes.All);

  [HttpGet("queue")]
  public async Task<ActionResult<IReadOnlyList<RenewalQueueItemDto>>> Queue(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    IQueryable<Tenancy> query = db.Tenancies.AsNoTracking()
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Include(t => t.Tenant)
      .Include(t => t.Owner)
      .Where(t => t.Status == TenancyStatuses.Active);

    query = role switch
    {
      "admin" or "vtp" or "society" => query,
      "owner" => query.Where(t => t.OwnerUserId == userId),
      "tenant" => query.Where(t => t.TenantUserId == userId),
      _ => query.Where(_ => false),
    };

    var tenancies = await query.ToListAsync(ct);
    var items = new List<RenewalQueueItemDto>();

    foreach (var t in tenancies)
    {
      if (t.RenewalOutcome is RenewalOutcomes.Renewed or RenewalOutcomes.NotRenewing)
      {
        continue;
      }

      var days = RenewalMilestoneHelper.DaysUntilEnd(t.EndDateUtc);
      var milestone = RenewalMilestoneHelper.CurrentMilestone(days);
      if (milestone is null && days >= 0)
      {
        continue;
      }

      if (days < 0 && t.RenewalOutcome != RenewalOutcomes.Renewed && t.RenewalOutcome != RenewalOutcomes.NotRenewing)
      {
        milestone = 0;
      }

      if (milestone is null)
      {
        continue;
      }

      items.Add(MapQueueItem(t, days, milestone.Value));
    }

    return Ok(items.OrderBy(i => i.DaysUntilEnd).ToList());
  }

  [HttpPatch("tenancies/{id:guid}/outcome")]
  public async Task<ActionResult<RenewalQueueItemDto>> RecordOutcome(
    Guid id,
    [FromBody] RecordRenewalOutcomeRequest body,
    CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    if (role is not ("admin" or "owner" or "tenant"))
    {
      return Forbid();
    }

    if (string.IsNullOrWhiteSpace(body.Outcome)
        || !RenewalOutcomes.All.Contains(body.Outcome.Trim(), StringComparer.Ordinal))
    {
      return BadRequest(new { message = "Invalid renewal outcome." });
    }

    var tenancy = await db.Tenancies
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Include(t => t.Tenant)
      .Include(t => t.Owner)
      .FirstOrDefaultAsync(t => t.Id == id, ct);

    if (tenancy is null || !CanAccess(tenancy, role, userId))
    {
      return NotFound();
    }

    var outcome = body.Outcome.Trim();
    if (role is not "admin" && outcome is RenewalOutcomes.Renewed)
    {
      return BadRequest(new { message = "Only admin can mark lease renewed." });
    }

    tenancy.RenewalOutcome = outcome;
    tenancy.RenewalNotes = string.IsNullOrWhiteSpace(body.Notes) ? null : body.Notes.Trim();
    tenancy.RenewalOutcomeRecordedAtUtc = DateTime.UtcNow;
    tenancy.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    var days = RenewalMilestoneHelper.DaysUntilEnd(tenancy.EndDateUtc);
    var milestone = RenewalMilestoneHelper.CurrentMilestone(days) ?? 0;
    return Ok(MapQueueItem(tenancy, days, milestone));
  }

  internal static RenewalQueueItemDto MapQueueItem(Tenancy t, int daysUntilEnd, int milestoneDays) =>
    new(
      t.Id,
      t.Property?.Project?.Name ?? "—",
      TenanciesController.Map(t),
      daysUntilEnd,
      milestoneDays,
      t.RenewalOutcome ?? RenewalOutcomes.Pending,
      t.RenewalOutcomeRecordedAtUtc,
      t.RenewalNotes);

  private static bool CanAccess(Tenancy t, string role, Guid userId) =>
    role switch
    {
      "admin" => true,
      "owner" => t.OwnerUserId == userId,
      "tenant" => t.TenantUserId == userId,
      _ => false,
    };
}

[ApiController]
[Route("api/admin/renewals")]
[Authorize(Roles = "admin")]
public class AdminRenewalsController(MyStayRoDbContext db) : ControllerBase
{
  /// <summary>RENT-007 — extend active lease and mark renewed.</summary>
  [HttpPost("tenancies/{id:guid}/extend")]
  public async Task<ActionResult<TenancyDto>> ExtendLease(
    Guid id,
    [FromBody] ExtendTenancyRequest body,
    CancellationToken ct)
  {
    var tenancy = await db.Tenancies
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Include(t => t.Tenant)
      .Include(t => t.Owner)
      .FirstOrDefaultAsync(t => t.Id == id, ct);

    if (tenancy is null || tenancy.Status != TenancyStatuses.Active)
    {
      return NotFound();
    }

    var months = body.ExtensionMonths is > 0 and <= 36 ? body.ExtensionMonths : 11;
    tenancy.EndDateUtc = tenancy.EndDateUtc.AddMonths(months);
    if (body.AgreedRent is > 0)
    {
      tenancy.AgreedRent = body.AgreedRent.Value;
    }

    tenancy.RenewalOutcome = RenewalOutcomes.Renewed;
    tenancy.RenewalOutcomeRecordedAtUtc = DateTime.UtcNow;
    tenancy.RenewalNotes = string.IsNullOrWhiteSpace(body.Notes) ? "Lease extended by admin." : body.Notes.Trim();
    tenancy.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(TenanciesController.Map(tenancy));
  }
}