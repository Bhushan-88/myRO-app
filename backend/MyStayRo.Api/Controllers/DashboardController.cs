using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet("kpis")]
  public async Task<ActionResult<DashboardResponse>> Kpis(CancellationToken ct)
  {
    var role = User.FindFirstValue("role") ?? "admin";
    _ = Guid.TryParse(User.FindFirstValue("sub"), out var userId);

    var available = await db.Properties.CountAsync(p => p.ListingStatus == "Available", ct);
    var pending = await db.Properties.CountAsync(
      p => p.ListingStatus == "Pending Verification" || p.ListingStatus == "Changes Required",
      ct);
    var openEnquiries = await db.Enquiries.CountAsync(
      e => e.Status != "Closed — Successful" && e.Status != "Closed — Unsuccessful" && e.Status != "Cancelled",
      ct);
    var projects = await db.Projects.CountAsync(ct);

    var openTickets = await db.ServiceTickets.CountAsync(
      t => t.Status == ServiceTicketStatuses.Open || t.Status == ServiceTicketStatuses.InProgress,
      ct);

    var renewalDue = await db.Tenancies.AsNoTracking()
      .CountAsync(
        t => t.Status == TenancyStatuses.Active
             && t.RenewalOutcome != RenewalOutcomes.Renewed
             && t.RenewalOutcome != RenewalOutcomes.NotRenewing
             && t.EndDateUtc <= DateTime.UtcNow.Date.AddDays(90),
        ct);

    var activeTenancies = await db.Tenancies.AsNoTracking()
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Where(t => t.Status == TenancyStatuses.Active)
      .ToListAsync(ct);

    var vtpShare = 0;
    var societyShare = 0;
    foreach (var t in activeTenancies)
    {
      var project = t.Property?.Project;
      if (project is null)
      {
        continue;
      }

      var post = RevenueSplitCalculator.UsesPostSocietySplit(project, t.StartDateUtc);
      var split = RevenueSplitCalculator.Allocate(t.AgreedRent, post);
      vtpShare += split.Vtp;
      societyShare += split.Society;
    }

    static string InrK(int amount) => amount >= 100000 ? $"₹{amount / 100000m:0.#}L" : $"₹{amount:N0}";

    var ownerPropertyCount = userId != Guid.Empty
      ? await db.Properties.CountAsync(p => p.OwnerUserId == userId, ct)
      : 0;
    var ownerOpenEnquiries = userId != Guid.Empty
      ? await db.Enquiries.CountAsync(
        e => db.Properties.Any(p => p.Id == e.PropertyId && p.OwnerUserId == userId)
             && e.Status != "Closed — Successful"
             && e.Status != "Closed — Unsuccessful"
             && e.Status != "Cancelled",
        ct)
      : 0;
    var ownerPending = userId != Guid.Empty
      ? await db.Properties.CountAsync(
        p => p.OwnerUserId == userId
             && (p.ListingStatus == "Pending Verification" || p.ListingStatus == "Changes Required"),
        ct)
      : 0;
    var ownerConsent = userId != Guid.Empty
      ? await db.OwnerConsents.AsNoTracking()
        .Where(c => c.OwnerUserId == userId)
        .OrderByDescending(c => c.UpdatedAtUtc)
        .Select(c => new { c.Status, c.ConsentVersion })
        .FirstOrDefaultAsync(ct)
      : null;

    var tenantEnquiries = userId != Guid.Empty
      ? await db.Enquiries.CountAsync(
        e => e.TenantUserId == userId
             && e.Status != "Closed — Successful"
             && e.Status != "Closed — Unsuccessful"
             && e.Status != "Cancelled",
        ct)
      : 0;
    var tenantDocsPending = userId != Guid.Empty
      ? await db.Documents.CountAsync(
        d => d.UploadedByUserId == userId && d.ReviewStatus == DocumentReviewStatuses.Pending,
        ct)
      : 0;
    var tenantEnquiry = userId != Guid.Empty
      ? await db.Enquiries.AsNoTracking()
        .Where(e => e.TenantUserId == userId)
        .OrderByDescending(e => e.CreatedAtUtc)
        .FirstOrDefaultAsync(ct)
      : null;
    var tenantTenancy = userId != Guid.Empty
      ? await db.Tenancies.AsNoTracking()
        .AnyAsync(t => t.TenantUserId == userId && t.Status == TenancyStatuses.Active, ct)
      : false;

    IReadOnlyList<DashboardKpiDto> kpis = role switch
    {
      "owner" =>
      [
        new DashboardKpiDto("My properties", ownerPropertyCount.ToString(), "Managed listings"),
        new DashboardKpiDto("Active enquiries", ownerOpenEnquiries.ToString(), "On your units"),
        new DashboardKpiDto(
          "Consent status",
          ownerConsent?.Status ?? "—",
          ownerConsent is not null ? $"v{ownerConsent.ConsentVersion}" : "Not recorded"),
        new DashboardKpiDto("Pending verification", ownerPending.ToString(), "Your listings"),
      ],
      "tenant" =>
      [
        new DashboardKpiDto("My enquiries", tenantEnquiries.ToString(), "In progress"),
        new DashboardKpiDto("Documents pending", tenantDocsPending.ToString(), "Awaiting review"),
        new DashboardKpiDto(
          "Police verification",
          tenantEnquiry?.PoliceVerificationStatus ?? "—",
          tenantEnquiry?.Status ?? "No enquiry"),
        new DashboardKpiDto("Active tenancy", tenantTenancy ? "Yes" : "—", "Current lease"),
      ],
      "vtp" =>
      [
        new DashboardKpiDto("Projects", projects.ToString(), "Portfolio"),
        new DashboardKpiDto("Available units", available.ToString(), "Tenant discovery"),
        new DashboardKpiDto("Open enquiries", openEnquiries.ToString(), "Leasing pipeline"),
        new DashboardKpiDto("Facilitation (VTP)", InrK(vtpShare), "Active tenancies"),
      ],
      "society" =>
      [
        new DashboardKpiDto("Available units", available.ToString(), "Inventory"),
        new DashboardKpiDto("Active tenancies", activeTenancies.Count.ToString(), "Occupied program"),
        new DashboardKpiDto("Open tickets", openTickets.ToString(), "Resident services"),
        new DashboardKpiDto("Revenue share", InrK(societyShare), "Post-formation split"),
      ],
      _ =>
      [
        new DashboardKpiDto("Active listings", available.ToString(), "Verified & available"),
        new DashboardKpiDto("Open enquiries", openEnquiries.ToString(), "Requires follow-up"),
        new DashboardKpiDto("Open tickets", openTickets.ToString(), "Service queue"),
        new DashboardKpiDto("Renewals (90d)", renewalDue.ToString(), "Milestones due"),
        new DashboardKpiDto("Pending verification", pending.ToString(), "Property queue"),
      ],
    };

    return Ok(new DashboardResponse(kpis));
  }
}