namespace MyStayRo.Api.Data.Entities;

public class OwnerConsent
{
  public Guid Id { get; set; }
  public Guid OwnerUserId { get; set; }
  public AppUser? Owner { get; set; }

  /// <summary>Active, Pending, WithdrawalRequested, Withdrawn</summary>
  public required string Status { get; set; }

  public required string ConsentVersion { get; set; }
  public required string Purpose { get; set; }
  public string? ConsentTextSnapshot { get; set; }

  public DateTime? ConsentedAtUtc { get; set; }
  public DateTime? WithdrawalRequestedAtUtc { get; set; }
  public string? AdminRemarks { get; set; }
  public DateTime CreatedAtUtc { get; set; }
  public DateTime UpdatedAtUtc { get; set; }
}