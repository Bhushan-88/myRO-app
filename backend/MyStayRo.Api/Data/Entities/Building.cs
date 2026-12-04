namespace MyStayRo.Api.Data.Entities;

public class Building
{
  public Guid Id { get; set; }
  public Guid ProjectId { get; set; }
  public Project? Project { get; set; }
  public required string Name { get; set; }
  public string? Wing { get; set; }
}