using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Services;

public class AuditRecorder(MyStayRoDbContext db)
{
  public async Task RecordAsync(
    string category,
    string action,
    string summary,
    Guid? actorUserId = null,
    string? actorEmail = null,
    string? entityType = null,
    Guid? entityId = null,
    CancellationToken ct = default)
  {
    db.AuditEvents.Add(new AuditEvent
    {
      Id = Guid.NewGuid(),
      OccurredAtUtc = DateTime.UtcNow,
      Category = category,
      Action = action,
      Summary = summary,
      ActorUserId = actorUserId,
      ActorEmail = actorEmail,
      EntityType = entityType,
      EntityId = entityId,
    });
    await db.SaveChangesAsync(ct);
  }
}