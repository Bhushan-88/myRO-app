namespace MyStayRo.Api.Data.Entities;

/// <summary>MYR-315 — document metadata; binary in local App_Data store (Azure Blob in prod).</summary>
public class DocumentRecord
{
  public Guid Id { get; set; }
  public required string DocumentType { get; set; }
  public required string FileName { get; set; }
  public required string StorageKey { get; set; }
  public Guid? PropertyId { get; set; }
  public PropertyUnit? Property { get; set; }
  public Guid? EnquiryId { get; set; }
  public Enquiry? Enquiry { get; set; }
  public Guid UploadedByUserId { get; set; }
  public AppUser? UploadedBy { get; set; }
  public required string ReviewStatus { get; set; }
  public string? ReviewRemarks { get; set; }
  public DateTime CreatedAtUtc { get; set; }
  public DateTime? ReviewedAtUtc { get; set; }
}