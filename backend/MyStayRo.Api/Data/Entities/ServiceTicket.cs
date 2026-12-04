namespace MyStayRo.Api.Data.Entities;

/// <summary>RENT-002 / MYR-341 — owner/tenant service requests.</summary>
public class ServiceTicket
{
  public Guid Id { get; set; }
  public Guid? PropertyId { get; set; }
  public PropertyUnit? Property { get; set; }
  public Guid? TenancyId { get; set; }
  public Tenancy? Tenancy { get; set; }
  public Guid RaisedByUserId { get; set; }
  public AppUser? RaisedBy { get; set; }
  public required string RaisedByRole { get; set; }
  public required string Category { get; set; }
  public required string Subject { get; set; }
  public string? Description { get; set; }
  public required string Status { get; set; }
  public Guid? AssignedAdminUserId { get; set; }
  public AppUser? AssignedAdmin { get; set; }
  public string? AdminRemarks { get; set; }
  public DateTime CreatedAtUtc { get; set; }
  public DateTime UpdatedAtUtc { get; set; }
}