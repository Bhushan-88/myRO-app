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

/// <summary>MYR-354 / REV-002 — facilitation fee allocation from active tenancies.</summary>
[ApiController]
[Route("api")]
[Authorize]
public class RevenueController(MyStayRoDbContext db) : ControllerBase
{
  [HttpGet("admin/revenue/report")]
  [Authorize(Roles = "admin")]
  public Task<ActionResult<RevenueReportDto>> AdminReport(
    [FromQuery] Guid? projectId,
    CancellationToken ct) =>
    BuildReportAsync("admin", projectId, ct);

  [HttpGet("revenue/report")]
  public Task<ActionResult<RevenueReportDto>> RoleReport(
    [FromQuery] Guid? projectId,
    CancellationToken ct)
  {
    var role = User.FindFirstValue("role") ?? "";
    return role is not ("admin" or "vtp" or "society")
      ? Task.FromResult<ActionResult<RevenueReportDto>>(Forbid())
      : BuildReportAsync(role, projectId, ct);
  }

  private async Task<ActionResult<RevenueReportDto>> BuildReportAsync(
    string role,
    Guid? projectId,
    CancellationToken ct)
  {
    var occupiedUnits = await db.Properties.AsNoTracking()
      .CountAsync(p => p.ListingStatus == "Occupied", ct);

    var query = db.Tenancies.AsNoTracking()
      .Include(t => t.Property).ThenInclude(p => p!.Building)
      .Include(t => t.Property).ThenInclude(p => p!.Project)
      .Where(t => t.Status == TenancyStatuses.Active);

    if (projectId is not null)
    {
      query = query.Where(t => t.Property != null && t.Property.ProjectId == projectId);
    }

    var tenancies = await query.OrderBy(t => t.Property!.Project!.Name).ThenBy(t => t.StartDateUtc).ToListAsync(ct);
    var lines = new List<RevenueLineItemDto>();
    var byProject = new Dictionary<Guid, ProjectAccumulator>();

    foreach (var t in tenancies)
    {
      var project = t.Property?.Project;
      if (project is null)
      {
        continue;
      }

      var postSociety = RevenueSplitCalculator.UsesPostSocietySplit(project, t.StartDateUtc);
      var fee = t.AgreedRent;
      var (myStayRo, vtp, society) = RevenueSplitCalculator.Allocate(fee, postSociety);
      var label = $"{t.Property!.Building?.Name ?? "—"} · {t.Property.UnitCode}";

      lines.Add(new RevenueLineItemDto(
        t.Id,
        project.Id,
        project.Name,
        label,
        fee,
        postSociety ? "PostSociety" : "PreSociety",
        myStayRo,
        vtp,
        society));

      if (!byProject.TryGetValue(project.Id, out var acc))
      {
        acc = new ProjectAccumulator(project);
        byProject[project.Id] = acc;
      }

      acc.Add(fee, myStayRo, vtp, society);
    }

    var summary = new RevenueSummaryDto(
      tenancies.Count,
      occupiedUnits,
      lines.Sum(l => l.FeeBasis),
      lines.Sum(l => l.MyStayRoShare),
      lines.Sum(l => l.VtpShare),
      lines.Sum(l => l.SocietyShare));

    var projects = byProject.Values
      .OrderBy(p => p.Project.Name)
      .Select(p => new RevenueProjectSummaryDto(
        p.Project.Id,
        p.Project.Name,
        p.Project.SocietyFormed,
        p.Project.SocietyFormedEffectiveDate,
        p.ActiveTenancies,
        p.TotalFee,
        p.MyStayRoShare,
        p.VtpShare,
        p.SocietyShare))
      .ToList();

    var report = new RevenueReportDto(summary, projects, lines);
    return Ok(ApplyRoleVisibility(role, report));
  }

  private static RevenueReportDto ApplyRoleVisibility(string role, RevenueReportDto full) =>
    role switch
    {
      "vtp" => full with
      {
        Summary = full.Summary with
        {
          MyStayRoShare = 0,
          SocietyShare = 0,
        },
        ByProject = full.ByProject
          .Select(p => p with { MyStayRoShare = 0, SocietyShare = 0 })
          .ToList(),
        Lines = full.Lines
          .Select(l => l with { MyStayRoShare = 0, SocietyShare = 0 })
          .ToList(),
      },
      "society" => full with
      {
        Summary = full.Summary with
        {
          TotalFacilitationFee = full.Summary.SocietyShare,
          MyStayRoShare = 0,
          VtpShare = 0,
        },
        ByProject = full.ByProject
          .Where(p => p.SocietyFormed)
          .Select(p => p with
          {
            TotalFee = p.SocietyShare,
            MyStayRoShare = 0,
            VtpShare = 0,
          })
          .ToList(),
        Lines = full.Lines
          .Where(l => l.SplitMode == "PostSociety")
          .Select(l => l with
          {
            FeeBasis = l.SocietyShare,
            MyStayRoShare = 0,
            VtpShare = 0,
          })
          .ToList(),
      },
      _ => full,
    };

  private sealed class ProjectAccumulator(Project project)
  {
    public Project Project { get; } = project;
    public int ActiveTenancies { get; private set; }
    public int TotalFee { get; private set; }
    public int MyStayRoShare { get; private set; }
    public int VtpShare { get; private set; }
    public int SocietyShare { get; private set; }

    public void Add(int fee, int myStayRo, int vtp, int society)
    {
      ActiveTenancies++;
      TotalFee += fee;
      MyStayRoShare += myStayRo;
      VtpShare += vtp;
      SocietyShare += society;
    }
  }
}