# MYR-118 — Role provisioning variants (documented)

**Baseline:** D-001 Option A (approved 2026-12-03)

## Public registration (`/auth/register`)

| Role | Shown in form? | API `POST /api/auth/register` |
|------|----------------|-------------------------------|
| Owner | Yes | Allowed |
| Tenant | Yes | Allowed |
| Admin | No (invitation-only) | Rejected |
| VTP | No | Rejected |
| Society | No | Rejected |

Invite-only roles receive: *"{Role} accounts require invitation (pending business policy)."* — message should read **invitation-only per approved policy**.

## Existing member login (`/login`)

All five roles may sign in **if** an account exists (seed/demo or admin-provisioned).

## Admin provisioning (future MYR-123)

1. Admin creates user: email, full name, role ∈ {admin, vtp, society}, project scope.  
2. System issues invite (email link / temporary password).  
3. User sets password and optional OTP on first login.

## Source of truth in code

| Layer | Location |
|-------|----------|
| UI constants | `frontend/.../core/models/user-role.ts` |
| UI registration | `register.component.ts` — `registerableRoles` |
| API | `AuthController` — `SelfRegisterRoles`, `InviteOnlyRoles` |
| Policy doc | `backend/.../Configuration/AccountPolicy.cs` |