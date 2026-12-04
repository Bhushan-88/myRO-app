namespace MyStayRo.Api.Data.Entities;

public class Enquiry
{
  public Guid Id { get; set; }
  public Guid PropertyId { get; set; }
  public PropertyUnit? Property { get; set; }
  public Guid? TenantUserId { get; set; }
  public AppUser? Tenant { get; set; }
  public Guid? AssignedAdminUserId { get; set; }
  public AppUser? AssignedAdmin { get; set; }
  public required string TenantDisplayName { get; set; }
  public required string Status { get; set; }
  public string? Message { get; set; }
  public string? AdminRemarks { get; set; }
  public DateTime CreatedAtUtc { get; set; }
  public DateTime? StatusUpdatedAtUtc { get; set; }
  public string? PoliceVerificationStatus { get; set; }
}