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
public class ServiceTicketsController(MyStayRoDbContext db, AuditRecorder audit) : ControllerBase
{
  [HttpGet("statuses")]
  public ActionResult<IReadOnlyList<string>> Statuses() => Ok(ServiceTicketStatuses.All);

  [HttpGet("categories")]
  public ActionResult<IReadOnlyList<string>> Categories() => Ok(ServiceTicketCategories.All);

  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<ServiceTicketDto>>> List(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    IQueryable<ServiceTicket> query = db.ServiceTickets.AsNoTracking()
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.RaisedBy)
      .Include(t => t.AssignedAdmin);

    query = role switch
    {
      "admin" or "vtp" or "society" => query,
      "owner" => query.Where(t =>
        t.RaisedByUserId == userId || (t.Property != null && t.Property.OwnerUserId == userId)),
      "tenant" => query.Where(t => t.RaisedByUserId == userId),
      _ => query.Where(_ => false),
    };

    var list = await query.OrderByDescending(t => t.CreatedAtUtc).ToListAsync(ct);
    return Ok(list.Select(Map).ToList());
  }

  [HttpPost]
  public async Task<ActionResult<ServiceTicketDto>> Create([FromBody] CreateServiceTicketRequest body, CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    if (role is not ("owner" or "tenant"))
    {
      return Forbid();
    }

    var err = ValidateCreate(body);
    if (err is not null)
    {
      return BadRequest(new { message = err });
    }

    Guid? propertyId = body.PropertyId;
    Guid? tenancyId = body.TenancyId;

    if (tenancyId is null && propertyId is null)
    {
      var linked = await db.Tenancies.AsNoTracking()
        .FirstOrDefaultAsync(
          t => t.Status == TenancyStatuses.Active
               && (role == "tenant" ? t.TenantUserId == userId : t.OwnerUserId == userId),
          ct);
      if (linked is not null)
      {
        tenancyId = linked.Id;
        propertyId = linked.PropertyId;
      }
    }

    if (tenancyId is not null)
    {
      var tenancy = await db.Tenancies.AsNoTracking()
        .Include(t => t.Property)
        .FirstOrDefaultAsync(t => t.Id == tenancyId, ct);
      if (tenancy is null || !CanLinkTenancy(tenancy, role, userId))
      {
        return BadRequest(new { message = "Invalid tenancy." });
      }

      propertyId = tenancy.PropertyId;
    }
    else if (propertyId is not null)
    {
      var property = await db.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.Id == propertyId, ct);
      if (property is null || !CanLinkProperty(property, role, userId))
      {
        return BadRequest(new { message = "Invalid property." });
      }
    }
    else
    {
      return BadRequest(new { message = "Link ticket to a property or tenancy." });
    }

    var ticket = new ServiceTicket
    {
      Id = Guid.NewGuid(),
      PropertyId = propertyId,
      TenancyId = tenancyId,
      RaisedByUserId = userId,
      RaisedByRole = role,
      Category = body.Category.Trim(),
      Subject = body.Subject.Trim(),
      Description = string.IsNullOrWhiteSpace(body.Description) ? null : body.Description.Trim(),
      Status = ServiceTicketStatuses.Open,
      CreatedAtUtc = DateTime.UtcNow,
      UpdatedAtUtc = DateTime.UtcNow,
    };
    db.ServiceTickets.Add(ticket);
    await db.SaveChangesAsync(ct);

    var actor = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId, ct);
    await audit.RecordAsync(
      "Service",
      "TicketCreated",
      ticket.Subject,
      userId,
      actor.Email,
      "service-ticket",
      ticket.Id,
      ct);

    await db.Entry(ticket).Reference(t => t.RaisedBy).LoadAsync(ct);
    await db.Entry(ticket).Reference(t => t.Property).Query().Include(p => p!.Building).LoadAsync(ct);

    return Ok(Map(ticket));
  }

  internal static ServiceTicketDto Map(ServiceTicket t)
  {
    var propertyLabel = t.Property is null
      ? "—"
      : $"{t.Property.Building?.Name ?? "—"} · {t.Property.UnitCode}";
    return new ServiceTicketDto(
      t.Id,
      t.PropertyId,
      propertyLabel,
      t.TenancyId,
      t.RaisedBy?.FullName ?? "—",
      t.RaisedByRole,
      t.Category,
      t.Subject,
      t.Description,
      t.Status,
      t.AssignedAdminUserId,
      t.AssignedAdmin?.FullName,
      t.AdminRemarks,
      t.CreatedAtUtc,
      t.UpdatedAtUtc);
  }

  private static string? ValidateCreate(CreateServiceTicketRequest body)
  {
    if (string.IsNullOrWhiteSpace(body.Subject))
    {
      return "Subject is required.";
    }

    if (string.IsNullOrWhiteSpace(body.Category)
        || !ServiceTicketCategories.All.Contains(body.Category.Trim(), StringComparer.Ordinal))
    {
      return "Invalid category.";
    }

    return null;
  }

  private static bool CanLinkProperty(PropertyUnit property, string role, Guid userId) =>
    role switch
    {
      "owner" => property.OwnerUserId == userId,
      "tenant" => true,
      _ => false,
    };

  private static bool CanLinkTenancy(Tenancy tenancy, string role, Guid userId) =>
    role switch
    {
      "tenant" => tenancy.TenantUserId == userId,
      "owner" => tenancy.OwnerUserId == userId,
      _ => false,
    };
}

[ApiController]
[Route("api/admin/service-tickets")]
[Authorize(Roles = "admin")]
public class AdminServiceTicketsController(MyStayRoDbContext db, AuditRecorder audit) : ControllerBase
{
  [HttpPatch("{id:guid}")]
  public async Task<ActionResult<ServiceTicketDto>> Update(
    Guid id,
    [FromBody] UpdateServiceTicketRequest body,
    CancellationToken ct)
  {
    var ticket = await db.ServiceTickets
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.RaisedBy)
      .Include(t => t.AssignedAdmin)
      .FirstOrDefaultAsync(t => t.Id == id, ct);

    if (ticket is null)
    {
      return NotFound();
    }

    if (!string.IsNullOrWhiteSpace(body.Status))
    {
      var status = body.Status.Trim();
      if (!ServiceTicketStatuses.All.Contains(status, StringComparer.Ordinal))
      {
        return BadRequest(new { message = "Invalid status." });
      }

      ticket.Status = status;
    }

    if (body.AssignedAdminUserId is not null)
    {
      if (body.AssignedAdminUserId == Guid.Empty)
      {
        ticket.AssignedAdminUserId = null;
      }
      else
      {
        var admin = await db.Users.AsNoTracking()
          .FirstOrDefaultAsync(u => u.Id == body.AssignedAdminUserId && u.Role == "admin", ct);
        if (admin is null)
        {
          return BadRequest(new { message = "Assigned user must be an admin." });
        }

        ticket.AssignedAdminUserId = body.AssignedAdminUserId;
      }
    }

    if (body.AdminRemarks is not null)
    {
      ticket.AdminRemarks = string.IsNullOrWhiteSpace(body.AdminRemarks) ? null : body.AdminRemarks.Trim();
    }

    ticket.UpdatedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    if (Guid.TryParse(User.FindFirstValue("sub"), out var actorId))
    {
      var actor = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == actorId, ct);
      await audit.RecordAsync(
        "Service",
        "TicketUpdated",
        $"{ticket.Subject} — {ticket.Status}",
        actorId,
        actor?.Email,
        "service-ticket",
        ticket.Id,
        ct);
    }

    if (ticket.AssignedAdminUserId is not null && ticket.AssignedAdmin is null)
    {
      await db.Entry(ticket).Reference(t => t.AssignedAdmin).LoadAsync(ct);
    }

    return Ok(ServiceTicketsController.Map(ticket));
  }
}