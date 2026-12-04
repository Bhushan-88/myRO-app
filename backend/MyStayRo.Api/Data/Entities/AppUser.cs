namespace MyStayRo.Api.Data.Entities;

public class AppUser
{
  public Guid Id { get; set; }
  public required string Email { get; set; }
  public required string PasswordHash { get; set; }
  public required string FullName { get; set; }
  public string? Phone { get; set; }
  public required string Role { get; set; }
  public bool IsActive { get; set; }
  public DateTime CreatedAtUtc { get; set; }
}