namespace MyStayRo.Api.Data.Entities;

public class Project
{
  public Guid Id { get; set; }
  public required string Name { get; set; }
  public required string City { get; set; }
  public bool SocietyFormed { get; set; }
  public DateTime? SocietyFormedEffectiveDate { get; set; }
  public ICollection<Building> Buildings { get; set; } = [];
  public ICollection<PropertyUnit> Properties { get; set; } = [];
}