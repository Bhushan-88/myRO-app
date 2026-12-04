using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Services;

public static class TenancyActivationService
{
  public static async Task<Tenancy?> EnsureActiveTenancyAsync(
    MyStayRoDbContext db,
    Enquiry enquiry,
    CancellationToken ct)
  {
    var existing = await db.Tenancies.AsNoTracking()
      .FirstOrDefaultAsync(t => t.EnquiryId == enquiry.Id, ct);
    if (existing is not null)
    {
      return existing;
    }

    if (enquiry.TenantUserId is null)
    {
      return null;
    }

    var property = enquiry.Property;
    if (property is null)
    {
      property = await db.Properties.AsNoTracking().FirstAsync(p => p.Id == enquiry.PropertyId, ct);
    }

    var activeOnProperty = await db.Tenancies.AsNoTracking()
      .AnyAsync(t => t.PropertyId == property.Id && t.Status == TenancyStatuses.Active, ct);
    if (activeOnProperty)
    {
      return null;
    }

    var start = DateTime.UtcNow.Date;
    var end = start.AddMonths(11);

    var tenancy = new Tenancy
    {
      Id = Guid.NewGuid(),
      PropertyId = property.Id,
      EnquiryId = enquiry.Id,
      TenantUserId = enquiry.TenantUserId.Value,
      OwnerUserId = property.OwnerUserId,
      AgreedRent = property.ProposedRent,
      StartDateUtc = start,
      EndDateUtc = end,
      Status = TenancyStatuses.Active,
      AgreementStatus = AgreementStatuses.Signed,
      HandoverCompletedAtUtc = DateTime.UtcNow,
      CreatedAtUtc = DateTime.UtcNow,
      UpdatedAtUtc = DateTime.UtcNow,
    };

    db.Tenancies.Add(tenancy);
    return tenancy;
  }
}