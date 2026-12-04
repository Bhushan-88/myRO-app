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
[Authorize]
public class TenanciesController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<TenancyDto>>> List(CancellationToken ct)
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
      .Include(t => t.Owner);

    query = role switch
    {
      "admin" => query,
      "tenant" => query.Where(t => t.TenantUserId == userId),
      "owner" => query.Where(t => t.OwnerUserId == userId),
      "society" or "vtp" => query,
      _ => query.Where(_ => false),
    };

    var list = await query.OrderByDescending(t => t.StartDateUtc).ToListAsync(ct);
    return Ok(list.Select(Map).ToList());
  }

  [HttpGet("{id:guid}")]
  public async Task<ActionResult<TenancyDto>> Get(Guid id, CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    var tenancy = await db.Tenancies.AsNoTracking()
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Include(t => t.Tenant)
      .Include(t => t.Owner)
      .FirstOrDefaultAsync(t => t.Id == id, ct);

    if (tenancy is null || !CanAccess(tenancy, role, userId))
    {
      return NotFound();
    }

    return Ok(Map(tenancy));
  }

  private static bool CanAccess(Tenancy t, string role, Guid userId) =>
    role switch
    {
      "admin" or "vtp" or "society" => true,
      "tenant" => t.TenantUserId == userId,
      "owner" => t.OwnerUserId == userId,
      _ => false,
    };

  internal static TenancyDto Map(Tenancy t)
  {
    var building = t.Property?.Building?.Name ?? "—";
    var unit = t.Property?.UnitCode ?? "—";
    return new TenancyDto(
      t.Id,
      t.PropertyId,
      $"{building} · {unit}",
      t.Property?.Project?.Name ?? "—",
      t.Tenant?.FullName ?? "—",
      t.Owner?.FullName,
      t.AgreedRent,
      t.StartDateUtc,
      t.EndDateUtc,
      t.Status,
      t.AgreementStatus,
      t.HandoverCompletedAtUtc,
      t.EnquiryId,
      t.RenewalOutcome,
      t.RenewalOutcomeRecordedAtUtc,
      t.RenewalNotes);
  }
}

[ApiController]
[Route("api/admin/tenancies")]
[Authorize(Roles = "admin")]
public class AdminTenanciesController(MyStayRoDbContext db) : ControllerBase
{
  [HttpPost("{id:guid}/handover")]
  public async Task<ActionResult<TenancyDto>> CompleteHandover(
    Guid id,
    [FromBody] CompleteHandoverRequest body,
    CancellationToken ct)
  {
    var tenancy = await db.Tenancies
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Include(t => t.Tenant)
      .Include(t => t.Owner)
      .FirstOrDefaultAsync(t => t.Id == id, ct);

    if (tenancy is null)
    {
      return NotFound();
    }

    if (body.HandoverCompleted)
    {
      tenancy.HandoverCompletedAtUtc = DateTime.UtcNow;
    }

    if (!string.IsNullOrWhiteSpace(body.AgreementStatus))
    {
      var a = body.AgreementStatus.Trim();
      if (!AgreementStatuses.All.Contains(a, StringComparer.Ordinal))
      {
        return BadRequest(new { message = "Invalid agreement status." });
      }

      tenancy.AgreementStatus = a;
    }

    tenancy.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(TenanciesController.Map(tenancy));
  }

  [HttpPost("{id:guid}/end")]
  public async Task<ActionResult<TenancyDto>> EndTenancy(Guid id, CancellationToken ct)
  {
    var tenancy = await db.Tenancies
      .Include(t => t.Tenant)
      .Include(t => t.Owner)
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .FirstOrDefaultAsync(t => t.Id == id, ct);

    if (tenancy is null)
    {
      return NotFound();
    }

    tenancy.Status = TenancyStatuses.Ended;
    tenancy.EndDateUtc = DateTime.UtcNow.Date;
    tenancy.UpdatedAtUtc = DateTime.UtcNow;

    if (tenancy.Property is not null && tenancy.Property.ListingStatus == "Occupied")
    {
      tenancy.Property.ListingStatus = "Available";
      tenancy.Property.UpdatedAtUtc = DateTime.UtcNow;
    }

    await db.SaveChangesAsync(ct);
    return Ok(TenanciesController.Map(tenancy));
  }
}