# MVP implementation status (engineering)

Last updated: handoff after audit + auth reset + CI pack.

## Delivered in codebase

| Area | MYR / notes | Status |
|------|-------------|--------|
| Five roles, auth, dashboards | MYR-101–120 | Done |
| Properties, search, enquiries | MYR-130–156 | Done |
| Documents (local upload) | MYR-315 | Done (Azure Blob post-MVP) |
| Leasing progress | MYR-156 | Done |
| Revenue split | MYR-354–355 | Done |
| Service tickets & renewals | MYR-341–346 | Done |
| Operational reports | MYR-356 | Done |
| Derived + persisted audit | MYR-212, MYR-307 | Done (migration `AddAuditEvents`) |
| Password reset API + UI | MYR-115 | Done (demo OTP `123456`) |
| Unit + integration tests | MYR-507–511 | 17 tests (`ApiIntegrationTests` + rules) |
| CI | — | `.github/workflows/ci.yml` |
| Pilot readiness scripts | MYR-601, MYR-603, MYR-605 | `pilot-readiness-validation.ps1`, `pilot-data-snapshot.ps1` |
| Phase 1 walkthrough assets | MYR-176–178 prep | Docs + `/prototype-walkthrough` |

## Human / process gates (not automatable)

| Item | MYR |
|------|-----|
| Stakeholder signatures | MYR-178 |
| Formal UAT sign-off | MYR-514–515 |
| Pilot execution | MYR-601–607 |
| Full `docs/task.md` checkbox sync | — |

## Run locally

```powershell
cd C:\project1\myRO
.\docs\workflows\run-all-validation.ps1
```

Demo password: `Demo@123`.