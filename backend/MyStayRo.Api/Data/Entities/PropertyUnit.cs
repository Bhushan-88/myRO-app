namespace MyStayRo.Api.Data.Entities;

public class PropertyUnit
{
  public Guid Id { get; set; }
  public Guid ProjectId { get; set; }
  public Project? Project { get; set; }
  public Guid? BuildingId { get; set; }
  public Building? Building { get; set; }
  public Guid? OwnerUserId { get; set; }
  public AppUser? Owner { get; set; }
  public required string UnitCode { get; set; }
  public required string UnitType { get; set; }
  public int SizeSqFt { get; set; }
  public required string Furnishing { get; set; }
  public int ProposedRent { get; set; }
  public required string ListingStatus { get; set; }
  public string? VerificationRemarks { get; set; }
  public DateTime UpdatedAtUtc { get; set; }
}