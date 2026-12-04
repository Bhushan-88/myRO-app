using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Services;

/// <summary>MYR-136 — derived activity feed from operational records (no separate audit store in MVP).</summary>
public static class ActivityFeedBuilder
{
  public static async Task<IReadOnlyList<ActivityEventDto>> BuildAsync(
    MyStayRoDbContext db,
    int limit,
    CancellationToken ct)
  {
    var events = new List<ActivityEventDto>();
    var take = Math.Clamp(limit, 1, 200);

    var stored = await db.AuditEvents.AsNoTracking()
      .OrderByDescending(e => e.OccurredAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var a in stored)
    {
      events.Add(new ActivityEventDto(
        a.OccurredAtUtc,
        a.Category,
        a.Summary,
        a.ActorEmail,
        a.EntityType ?? "audit",
        a.EntityId));
    }

    var enquiries = await db.Enquiries.AsNoTracking()
      .Include(e => e.Property).ThenInclude(p => p!.Building)
      .Include(e => e.Tenant)
      .OrderByDescending(e => e.StatusUpdatedAtUtc ?? e.CreatedAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var e in enquiries)
    {
      var label = e.Property is null ? "—" : $"{e.Property.Building?.Name ?? "—"} · {e.Property.UnitCode}";
      var at = e.StatusUpdatedAtUtc ?? e.CreatedAtUtc;
      var verb = e.StatusUpdatedAtUtc is not null ? "Status updated" : "Created";
      events.Add(new ActivityEventDto(
        at,
        "Enquiry",
        $"{verb}: {e.Status} — {label} ({e.TenantDisplayName})",
        e.Tenant?.FullName,
        "enquiry",
        e.Id));
    }

    var documents = await db.Documents.AsNoTracking()
      .Include(d => d.UploadedBy)
      .OrderByDescending(d => d.ReviewedAtUtc ?? d.CreatedAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var d in documents)
    {
      var at = d.ReviewedAtUtc ?? d.CreatedAtUtc;
      var summary = d.ReviewedAtUtc is not null
        ? $"Reviewed: {d.DocumentType} → {d.ReviewStatus}"
        : $"Uploaded: {d.DocumentType} ({d.FileName})";
      events.Add(new ActivityEventDto(at, "Document", summary, d.UploadedBy?.FullName, "document", d.Id));
    }

    var tickets = await db.ServiceTickets.AsNoTracking()
      .Include(t => t.RaisedBy)
      .OrderByDescending(t => t.UpdatedAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var t in tickets)
    {
      events.Add(new ActivityEventDto(
        t.UpdatedAtUtc,
        "Service",
        $"{t.Subject} — {t.Status}",
        t.RaisedBy?.FullName,
        "service-ticket",
        t.Id));
    }

    var tenancies = await db.Tenancies.AsNoTracking()
      .Include(t => t.Tenant)
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .OrderByDescending(t => t.RenewalOutcomeRecordedAtUtc ?? t.UpdatedAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var t in tenancies)
    {
      var at = t.RenewalOutcomeRecordedAtUtc ?? t.UpdatedAtUtc;
      var unit = t.Property is null ? "—" : $"{t.Property.Building?.Name ?? "—"} · {t.Property.UnitCode}";
      var summary = t.RenewalOutcomeRecordedAtUtc is not null
        ? $"Renewal: {t.RenewalOutcome} — {unit}"
        : $"Tenancy {t.Status} — {unit} ({t.Tenant?.FullName ?? "—"})";
      events.Add(new ActivityEventDto(at, "Tenancy", summary, t.Tenant?.FullName, "tenancy", t.Id));
    }

    var consents = await db.OwnerConsents.AsNoTracking()
      .Include(c => c.Owner)
      .OrderByDescending(c => c.UpdatedAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var c in consents)
    {
      events.Add(new ActivityEventDto(
        c.UpdatedAtUtc,
        "Consent",
        $"Owner consent {c.Status} (v{c.ConsentVersion})",
        c.Owner?.FullName,
        "consent",
        c.Id));
    }

    var properties = await db.Properties.AsNoTracking()
      .Include(p => p.Building)
      .OrderByDescending(p => p.UpdatedAtUtc)
      .Take(take)
      .ToListAsync(ct);

    foreach (var p in properties)
    {
      events.Add(new ActivityEventDto(
        p.UpdatedAtUtc,
        "Property",
        $"Listing {p.ListingStatus} — {p.Building?.Name ?? "—"} · {p.UnitCode}",
        null,
        "property",
        p.Id));
    }

    return events
      .OrderByDescending(e => e.OccurredAtUtc)
      .Take(take)
      .ToList();
  }
}