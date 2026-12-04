namespace MyStayRo.Api.Services;

public record PendingPasswordReset(string Email, string OtpCode);

public class PasswordResetSessionStore
{
  private readonly Dictionary<string, PendingPasswordReset> _pending = new(StringComparer.OrdinalIgnoreCase);

  public void Set(PendingPasswordReset reset) => _pending[reset.Email] = reset;

  public bool TryGet(string email, out PendingPasswordReset reset) => _pending.TryGetValue(email, out reset!);

  public void Remove(string email) => _pending.Remove(email);
}