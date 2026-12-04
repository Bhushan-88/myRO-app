namespace MyStayRo.Api.Data.Entities;

/// <summary>MYR-212 / MYR-307 — persisted operational and security audit trail.</summary>
public class AuditEvent
{
  public Guid Id { get; set; }
  public DateTime OccurredAtUtc { get; set; }
  public required string Category { get; set; }
  public required string Action { get; set; }
  public required string Summary { get; set; }
  public Guid? ActorUserId { get; set; }
  public string? ActorEmail { get; set; }
  public string? EntityType { get; set; }
  public Guid? EntityId { get; set; }
}