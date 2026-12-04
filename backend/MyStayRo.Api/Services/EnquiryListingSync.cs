using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Services;

/// <summary>MYR-318 — Keep listing status aligned with enquiry lifecycle.</summary>
public static class EnquiryListingSync
{
  private static readonly HashSet<string> LeasingEnquiryStatuses = new(StringComparer.Ordinal)
  {
    "Interested",
    "Documentation Pending",
    "Agreement in Progress",
  };

  private static readonly HashSet<string> ClosedOutcomes = new(StringComparer.Ordinal)
  {
    "Closed — Successful",
    "Closed — Unsuccessful",
    "Cancelled",
  };

  public static void OnEnquiryCreated(PropertyUnit property)
  {
    if (property.ListingStatus == "Available")
    {
      property.ListingStatus = "Enquiry Received";
    }

    property.UpdatedAtUtc = DateTime.UtcNow;
  }

  public static async Task ApplyEnquiryStatusChangeAsync(
    MyStayRoDbContext db,
    Enquiry enquiry,
    string newStatus,
    CancellationToken ct)
  {
    var property = enquiry.Property;
    if (property is null)
    {
      property = await db.Properties.FirstAsync(p => p.Id == enquiry.PropertyId, ct);
      enquiry.Property = property;
    }

    if (LeasingEnquiryStatuses.Contains(newStatus))
    {
      if (property.ListingStatus is "Available" or "Enquiry Received")
      {
        property.ListingStatus = "In Leasing Process";
      }
    }
    else if (string.Equals(newStatus, "Closed — Successful", StringComparison.Ordinal))
    {
      property.ListingStatus = "Occupied";
    }
    else if (ClosedOutcomes.Contains(newStatus))
    {
      await ReleaseListingIfNoOpenEnquiriesAsync(db, property, enquiry.Id, ct);
    }

    property.UpdatedAtUtc = DateTime.UtcNow;
  }

  public static bool IsOpenEnquiryStatus(string status) => !ClosedOutcomes.Contains(status);

  private static async Task ReleaseListingIfNoOpenEnquiriesAsync(
    MyStayRoDbContext db,
    PropertyUnit property,
    Guid excludeEnquiryId,
    CancellationToken ct)
  {
    var otherOpen = await db.Enquiries.AsNoTracking()
      .AnyAsync(e => e.PropertyId == property.Id && e.Id != excludeEnquiryId && !ClosedOutcomes.Contains(e.Status), ct);

    property.ListingStatus = otherOpen ? "Enquiry Received" : "Available";
  }
}