namespace MyStayRo.Api.Data.Entities;

/// <summary>MYR-335 / RENT-001 — active lease link (property, owner, tenant).</summary>
public class Tenancy
{
  public Guid Id { get; set; }
  public Guid PropertyId { get; set; }
  public PropertyUnit? Property { get; set; }
  public Guid? EnquiryId { get; set; }
  public Enquiry? Enquiry { get; set; }
  public Guid TenantUserId { get; set; }
  public AppUser? Tenant { get; set; }
  public Guid? OwnerUserId { get; set; }
  public AppUser? Owner { get; set; }
  public int AgreedRent { get; set; }
  public DateTime StartDateUtc { get; set; }
  public DateTime EndDateUtc { get; set; }
  public required string Status { get; set; }
  public required string AgreementStatus { get; set; }
  public DateTime? HandoverCompletedAtUtc { get; set; }
  public string? RenewalOutcome { get; set; }
  public DateTime? RenewalOutcomeRecordedAtUtc { get; set; }
  public string? RenewalNotes { get; set; }
  public DateTime CreatedAtUtc { get; set; }
  public DateTime UpdatedAtUtc { get; set; }
}