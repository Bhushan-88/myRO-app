namespace MyStayRo.Api.Data.Entities;

/// <summary>MYR-007 / PROP-007 — project-wise rent configuration.</summary>
public class RentBand
{
  public Guid Id { get; set; }
  public Guid ProjectId { get; set; }
  public Project? Project { get; set; }
  public string? Label { get; set; }
  public string? UnitType { get; set; }
  public int? MinSizeSqFt { get; set; }
  public int? MaxSizeSqFt { get; set; }
  public string? Furnishing { get; set; }
  public int MinRent { get; set; }
  public int MaxRent { get; set; }
  public DateTime UpdatedAtUtc { get; set; }
}