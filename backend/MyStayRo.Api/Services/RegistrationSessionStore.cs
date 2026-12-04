namespace MyStayRo.Api.Services;

public record PendingRegistration(string FullName, string Email, string Phone, string Role, string OtpCode);

public class RegistrationSessionStore
{
  private readonly Dictionary<string, PendingRegistration> _pending = new(StringComparer.OrdinalIgnoreCase);

  public void Set(PendingRegistration reg) => _pending[reg.Email] = reg;

  public bool TryGet(string email, out PendingRegistration reg) => _pending.TryGetValue(email, out reg!);

  public void Remove(string email) => _pending.Remove(email);
}