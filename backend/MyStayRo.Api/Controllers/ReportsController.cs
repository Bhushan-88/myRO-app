using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Controllers;

/// <summary>MYR-356 / RPT-001–003 — inventory, leasing and operational workflow summaries.</summary>
[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController(MyStayRoDbContext db) : ControllerBase
{
  private static readonly string[] ClosedEnquiryStatuses =
  [
    "Closed — Successful",
    "Closed — Unsuccessful",
    "Cancelled",
  ];

  [HttpGet("operational")]
  public async Task<ActionResult<OperationalReportDto>> Operational(
    [FromQuery] Guid? projectId,
    CancellationToken ct)
  {
    var role = User.FindFirstValue("role") ?? "";
    if (role is not ("admin" or "vtp" or "society"))
    {
      return Forbid();
    }

    IQueryable<Data.Entities.PropertyUnit> properties = db.Properties.AsNoTracking().Include(p => p.Project);
    IQueryable<Data.Entities.Enquiry> enquiries = db.Enquiries.AsNoTracking().Include(e => e.Property);
    IQueryable<Data.Entities.Tenancy> tenancies = db.Tenancies.AsNoTracking().Include(t => t.Property);
    IQueryable<Data.Entities.ServiceTicket> tickets = db.ServiceTickets.AsNoTracking();
    IQueryable<Data.Entities.DocumentRecord> documents = db.Documents.AsNoTracking();

    if (projectId is not null)
    {
      properties = properties.Where(p => p.ProjectId == projectId);
      enquiries = enquiries.Where(e => e.Property!.ProjectId == projectId);
      tenancies = tenancies.Where(t => t.Property!.ProjectId == projectId);
      tickets = tickets.Where(t => t.Property != null && t.Property.ProjectId == projectId);
      documents = documents.Where(d => d.Property != null && d.Property.ProjectId == projectId);
    }

    var propertyRows = await properties.ToListAsync(ct);
    var inventoryByStatus = propertyRows
      .GroupBy(p => p.ListingStatus)
      .Select(g => new LabelCountDto(g.Key, g.Count()))
      .OrderBy(x => x.Label)
      .ToList();

    var inventoryByProject = propertyRows
      .GroupBy(p => new { p.ProjectId, ProjectName = p.Project!.Name })
      .Select(g => new ProjectInventoryDto(
        g.Key.ProjectId,
        g.Key.ProjectName,
        g.Count(),
        g.Count(p => p.ListingStatus == "Available"),
        g.Count(p => p.ListingStatus == "Occupied"),
        g.Count(p => p.ListingStatus == "Pending Verification" || p.ListingStatus == "Changes Required")))
      .OrderBy(x => x.ProjectName)
      .ToList();

    var enquiryRows = await enquiries.ToListAsync(ct);
    var enquiriesByStatus = enquiryRows
      .GroupBy(e => e.Status)
      .Select(g => new LabelCountDto(g.Key, g.Count()))
      .OrderBy(x => x.Label)
      .ToList();

    var openEnquiries = enquiryRows.Count(e => !ClosedEnquiryStatuses.Contains(e.Status));
    var successfulClosures = enquiryRows.Count(e => e.Status == "Closed — Successful");
    var activeTenancies = await tenancies.CountAsync(t => t.Status == TenancyStatuses.Active, ct);

    var pendingVerification = await properties.CountAsync(
      p => p.ListingStatus == "Pending Verification" || p.ListingStatus == "Changes Required",
      ct);
    var documentsPending = await documents.CountAsync(d => d.ReviewStatus == DocumentReviewStatuses.Pending, ct);
    var openTickets = await tickets.CountAsync(
      t => t.Status == ServiceTicketStatuses.Open || t.Status == ServiceTicketStatuses.InProgress,
      ct);
    var ticketRows = await tickets.ToListAsync(ct);
    var ticketsByStatus = ticketRows
      .GroupBy(t => t.Status)
      .Select(g => new LabelCountDto(g.Key, g.Count()))
      .OrderBy(x => x.Label)
      .ToList();

    var renewalDue = await tenancies.CountAsync(
      t => t.Status == TenancyStatuses.Active
           && t.RenewalOutcome != RenewalOutcomes.Renewed
           && t.RenewalOutcome != RenewalOutcomes.NotRenewing
           && t.EndDateUtc <= DateTime.UtcNow.Date.AddDays(90),
      ct);

    var policePending = enquiryRows.Count(
      e => e.PoliceVerificationStatus == PoliceVerificationStatuses.Pending
           || e.PoliceVerificationStatus == PoliceVerificationStatuses.InProgress);

    var workflow = new OperationalWorkflowDto(
      pendingVerification,
      documentsPending,
      openTickets,
      renewalDue,
      policePending);

    var report = new OperationalReportDto(
      DateTime.UtcNow,
      new InventoryReportSectionDto(
        inventoryByStatus.Sum(x => x.Count),
        inventoryByStatus,
        inventoryByProject),
      new LeasingReportSectionDto(openEnquiries, successfulClosures, activeTenancies, enquiriesByStatus),
      workflow,
      new ServiceReportSectionDto(ticketsByStatus.Sum(x => x.Count), openTickets, ticketsByStatus));

    return Ok(ApplyRoleVisibility(role, report));
  }

  private static OperationalReportDto ApplyRoleVisibility(string role, OperationalReportDto full) =>
    role switch
    {
      "vtp" => full with
      {
        Workflow = full.Workflow with
        {
          DocumentsPendingReview = 0,
          PoliceVerificationPending = 0,
        },
      },
      "society" => full with
      {
        Workflow = full.Workflow with { DocumentsPendingReview = 0 },
      },
      _ => full,
    };
}