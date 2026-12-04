namespace MyStayRo.Api.Configuration;

/// <summary>
/// D-001 / MYR-003 — approved 2026-12-03. Option A: owner/tenant self-register; others invitation-only.
/// D-002 / MYR-004 — approved 2026-12-03. One role per account (no UserRoles table in MVP).
/// </summary>
public static class AccountPolicy
{
  public static readonly HashSet<string> SelfRegisterRoles =
    new(StringComparer.OrdinalIgnoreCase) { "owner", "tenant" };

  public static readonly HashSet<string> InviteOnlyRoles =
    new(StringComparer.OrdinalIgnoreCase) { "admin", "vtp", "society" };

  public static bool CanSelfRegister(string role) =>
    SelfRegisterRoles.Contains(role.Trim());

  public static bool IsInviteOnly(string role) =>
    InviteOnlyRoles.Contains(role.Trim());
}