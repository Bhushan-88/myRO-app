using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Services;

/// <summary>MYR-156 — tenant leasing / verification milestone view.</summary>
public static class LeasingProgressBuilder
{
  private static readonly string[] StepLabels =
  [
    "Enquiry submitted",
    "Documents uploaded & reviewed",
    "Police verification",
    "Rental agreement",
    "Handover",
    "Active tenancy",
  ];

  public static async Task<IReadOnlyList<TenantLeasingProgressDto>> ForTenantAsync(
    MyStayRoDbContext db,
    Guid tenantUserId,
    CancellationToken ct)
  {
    var enquiries = await db.Enquiries.AsNoTracking()
      .Include(e => e.Property).ThenInclude(p => p!.Building)
      .Include(e => e.Property).ThenInclude(p => p!.Project)
      .Where(e => e.TenantUserId == tenantUserId)
      .OrderByDescending(e => e.CreatedAtUtc)
      .ToListAsync(ct);

    if (enquiries.Count == 0)
    {
      return [];
    }

    var enquiryIds = enquiries.Select(e => e.Id).ToList();
    var docs = await db.Documents.AsNoTracking()
      .Where(d => d.EnquiryId != null && enquiryIds.Contains(d.EnquiryId.Value))
      .GroupBy(d => d.EnquiryId!.Value)
      .Select(g => new
      {
        EnquiryId = g.Key,
        Uploaded = g.Count(),
        Approved = g.Count(d => d.ReviewStatus == DocumentReviewStatuses.Approved),
      })
      .ToListAsync(ct);

    var tenancies = await db.Tenancies.AsNoTracking()
      .Where(t => t.EnquiryId != null && enquiryIds.Contains(t.EnquiryId.Value))
      .ToListAsync(ct);

    var docByEnquiry = docs.ToDictionary(x => x.EnquiryId);
    var tenancyByEnquiry = tenancies.Where(t => t.EnquiryId is not null)
      .ToDictionary(t => t.EnquiryId!.Value);

    return enquiries.Select(e =>
    {
      docByEnquiry.TryGetValue(e.Id, out var docCounts);
      tenancyByEnquiry.TryGetValue(e.Id, out var tenancy);
      var uploaded = docCounts?.Uploaded ?? 0;
      var approved = docCounts?.Approved ?? 0;
      var current = CurrentStepIndex(e, uploaded, approved, tenancy);
      var steps = BuildSteps(current, e, tenancy);
      var label = e.Property is null
        ? "—"
        : $"{e.Property.Project?.Name ?? "—"} — {e.Property.Building?.Name ?? "—"} · {e.Property.UnitCode}";

      return new TenantLeasingProgressDto(
        e.Id,
        label,
        e.Status,
        e.PoliceVerificationStatus,
        uploaded,
        approved,
        tenancy?.Status == TenancyStatuses.Active,
        steps);
    }).ToList();
  }

  private static int CurrentStepIndex(
    Enquiry e,
    int docsUploaded,
    int docsApproved,
    Tenancy? tenancy)
  {
    if (e.Status is "Closed — Unsuccessful" or "Cancelled")
    {
      return -1;
    }

    if (tenancy?.Status == TenancyStatuses.Active)
    {
      return 5;
    }

    if (e.Status == "Closed — Successful")
    {
      return tenancy?.HandoverCompletedAtUtc is not null ? 5 : 4;
    }

    return e.Status switch
    {
      "New" or "Contact Pending" or "Contacted" or "Interested" => 0,
      "Documentation Pending" when docsUploaded == 0 => 1,
      "Documentation Pending" when docsApproved == 0 => 1,
      "Documentation Pending" when e.PoliceVerificationStatus != PoliceVerificationStatuses.Completed => 2,
      "Documentation Pending" => 3,
      "Agreement in Progress" => 3,
      _ => docsUploaded > 0 ? 1 : 0,
    };
  }

  private static IReadOnlyList<LeasingProgressStepDto> BuildSteps(
    int currentIndex,
    Enquiry e,
    Tenancy? tenancy)
  {
    if (currentIndex < 0)
    {
      return StepLabels
        .Select((label, i) => new LeasingProgressStepDto($"s{i}", label, "pending"))
        .ToList();
    }

    var steps = new List<LeasingProgressStepDto>();
    for (var i = 0; i < StepLabels.Length; i++)
    {
      var state = i < currentIndex ? "done" : i == currentIndex ? "current" : "pending";
      if (i == 2 && e.PoliceVerificationStatus == PoliceVerificationStatuses.Completed)
      {
        state = "done";
      }

      if (i == 5 && tenancy?.Status == TenancyStatuses.Active)
      {
        state = "done";
      }

      steps.Add(new LeasingProgressStepDto($"s{i}", StepLabels[i], state));
    }

    return steps;
  }
}