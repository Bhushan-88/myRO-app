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

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EnquiriesController(MyStayRoDbContext db, AuditRecorder audit) : ControllerBase
{
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<EnquiryDto>>> List(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    IQueryable<Enquiry> query = db.Enquiries.AsNoTracking()
      .Include(e => e.Property).ThenInclude(p => p!.Building)
      .Include(e => e.Property).ThenInclude(p => p!.Project)
      .Include(e => e.AssignedAdmin);

    if (role == "tenant")
    {
      query = query.Where(e => e.TenantUserId == userId);
    }
    else if (role == "owner")
    {
      query = query.Where(e => e.Property!.OwnerUserId == userId);
    }

    var list = await query.OrderByDescending(e => e.CreatedAtUtc).ToListAsync(ct);
    return Ok(list.Select(Map).ToList());
  }

  [HttpGet("{id:guid}")]
  public async Task<ActionResult<EnquiryDetailDto>> Get(Guid id, CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    var enquiry = await LoadEnquiryDetailQuery().FirstOrDefaultAsync(e => e.Id == id, ct);

    if (enquiry is null || !CanAccess(enquiry, role, userId))
    {
      return NotFound();
    }

    return Ok(MapDetail(enquiry));
  }

  [Authorize(Roles = "admin")]
  [HttpPatch("{id:guid}")]
  public async Task<ActionResult<EnquiryDetailDto>> UpdateStatus(
    Guid id,
    [FromBody] UpdateEnquiryStatusRequest body,
    CancellationToken ct)
  {
    if (!EnquiryStatuses.IsValid(body.Status))
    {
      return BadRequest(new { message = "Invalid enquiry status." });
    }

    if (!Guid.TryParse(User.FindFirstValue("sub"), out var adminUserId))
    {
      return Unauthorized();
    }

    var enquiry = await db.Enquiries
      .Include(e => e.Property)
      .Include(e => e.AssignedAdmin)
      .FirstOrDefaultAsync(e => e.Id == id, ct);

    if (enquiry is null)
    {
      return NotFound();
    }

    if (body.PoliceVerificationStatus is not null)
    {
      if (!PoliceVerificationStatuses.IsValid(body.PoliceVerificationStatus))
      {
        return BadRequest(new { message = "Invalid police verification status." });
      }

      enquiry.PoliceVerificationStatus = body.PoliceVerificationStatus.Trim();
    }

    if (body.AssignedAdminUserId is Guid assignId)
    {
      var assigneeValid = await db.Users.AsNoTracking()
        .AnyAsync(u => u.Id == assignId && u.Role == "admin" && u.IsActive, ct);
      if (!assigneeValid)
      {
        return BadRequest(new { message = "Invalid assigned admin user." });
      }

      enquiry.AssignedAdminUserId = assignId;
    }
    else if (enquiry.AssignedAdminUserId is null)
    {
      enquiry.AssignedAdminUserId = adminUserId;
    }

    enquiry.Status = body.Status.Trim();
    enquiry.AdminRemarks = string.IsNullOrWhiteSpace(body.AdminRemarks) ? enquiry.AdminRemarks : body.AdminRemarks.Trim();
    enquiry.StatusUpdatedAtUtc = DateTime.UtcNow;

    await EnquiryListingSync.ApplyEnquiryStatusChangeAsync(db, enquiry, enquiry.Status, ct);

    if (string.Equals(enquiry.Status, "Closed — Successful", StringComparison.Ordinal))
    {
      await TenancyActivationService.EnsureActiveTenancyAsync(db, enquiry, ct);
    }

    await db.SaveChangesAsync(ct);

    var admin = await db.Users.AsNoTracking().FirstAsync(u => u.Id == adminUserId, ct);
    await audit.RecordAsync(
      "Enquiry",
      "StatusUpdated",
      $"Enquiry status → {enquiry.Status}",
      adminUserId,
      admin.Email,
      "enquiry",
      enquiry.Id,
      ct);

    var refreshed = await LoadEnquiryDetailQuery().FirstAsync(e => e.Id == id, ct);
    return Ok(MapDetail(refreshed));
  }

  [HttpGet("statuses")]
  public ActionResult<IReadOnlyList<string>> StatusOptions() => Ok(EnquiryStatuses.All);

  [Authorize(Roles = "admin")]
  [HttpGet("police-verification-queue")]
  public async Task<ActionResult<IReadOnlyList<EnquiryDto>>> PoliceVerificationQueue(CancellationToken ct)
  {
    var statuses = new[] { "Documentation Pending", "Agreement in Progress" };
    var list = await db.Enquiries.AsNoTracking()
      .Include(e => e.Property).ThenInclude(p => p!.Building)
      .Include(e => e.AssignedAdmin)
      .Where(e => statuses.Contains(e.Status))
      .OrderBy(e => e.PoliceVerificationStatus == PoliceVerificationStatuses.Completed)
      .ThenByDescending(e => e.CreatedAtUtc)
      .ToListAsync(ct);
    return Ok(list.Select(Map).ToList());
  }

  [HttpGet("police-verification-statuses")]
  public ActionResult<IReadOnlyList<string>> PoliceStatusOptions() => Ok(PoliceVerificationStatuses.All);

  [Authorize(Roles = "tenant")]
  [HttpPost]
  public async Task<ActionResult<EnquiryDto>> Create([FromBody] CreateEnquiryRequest body, CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var property = await db.Properties.FirstOrDefaultAsync(p => p.Id == body.PropertyId, ct);
    if (property is null || property.ListingStatus != "Available")
    {
      return BadRequest(new { message = "Property is not available for enquiry." });
    }

    var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
    var enquiry = new Enquiry
    {
      Id = Guid.NewGuid(),
      PropertyId = body.PropertyId,
      TenantUserId = userId,
      TenantDisplayName = user.FullName,
      Status = "New",
      Message = body.Message,
      CreatedAtUtc = DateTime.UtcNow,
    };
    db.Enquiries.Add(enquiry);
    EnquiryListingSync.OnEnquiryCreated(property);
    await db.SaveChangesAsync(ct);

    await audit.RecordAsync(
      "Enquiry",
      "Created",
      "Tenant raised property enquiry",
      userId,
      user.Email,
      "enquiry",
      enquiry.Id,
      ct);

    var created = await LoadEnquiryDetailQuery().FirstAsync(e => e.Id == enquiry.Id, ct);

    return CreatedAtAction(nameof(Get), new { id = enquiry.Id }, Map(created));
  }

  private IQueryable<Enquiry> LoadEnquiryDetailQuery() =>
    db.Enquiries.AsNoTracking()
      .Include(e => e.Property).ThenInclude(p => p!.Building)
      .Include(e => e.Property).ThenInclude(p => p!.Project)
      .Include(e => e.AssignedAdmin);

  private static bool CanAccess(Enquiry e, string role, Guid userId) =>
    role switch
    {
      "admin" => true,
      "tenant" => e.TenantUserId == userId,
      "owner" => e.Property?.OwnerUserId == userId,
      _ => false,
    };

  private static EnquiryDto Map(Enquiry e)
  {
    var building = e.Property?.Building?.Name ?? "—";
    var unit = e.Property?.UnitCode ?? "—";
    return new EnquiryDto(
      e.Id,
      e.PropertyId,
      $"{building} · {unit}",
      e.TenantDisplayName,
      e.Status,
      e.CreatedAtUtc,
      e.Message,
      e.AdminRemarks,
      e.StatusUpdatedAtUtc,
      e.AssignedAdmin?.FullName,
      e.Property?.ListingStatus ?? "—");
  }

  private static EnquiryDetailDto MapDetail(Enquiry e)
  {
    var dto = Map(e);
    return new EnquiryDetailDto(
      dto.Id,
      dto.PropertyId,
      dto.PropertyLabel,
      e.Property?.Project?.Name ?? "—",
      dto.TenantName,
      dto.Status,
      dto.CreatedAt,
      dto.Message,
      dto.AdminRemarks,
      dto.StatusUpdatedAt,
      e.Property?.ProposedRent ?? 0,
      dto.ListingStatus,
      e.AssignedAdminUserId,
      dto.AssignedAdminName,
      e.PoliceVerificationStatus);
  }
}