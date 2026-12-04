# Speckit delivery status — MyStayRo

Cycle: **spec.md → plan.md → task.md → implement → validate**

Reference flowchart: [MyStayRo_Application_Flowchart.pdf](./MyStayRo_Application_Flowchart.pdf)

## Phase gates

| Milestone | Speckit / task gate | Status | Evidence |
|-----------|---------------------|--------|----------|
| M0 | MYR-001…013 decision baseline | **Awaiting stakeholder sign-off** | `docs/decisions/phase-0-signoff-pack.md`, `stakeholder-signoff-sheet.md` |
| M1 | Phase 1 UI (MYR-101…179) | **Walkthrough ready** | All role routes implemented; [five-role-prototype-walkthrough.md](./five-role-prototype-walkthrough.md), `/prototype-walkthrough` |
| M2 | Phase 2 foundation (MYR-201…218) | **Strong** | EF migrations (incl. `AddAuditEvents`), JWT, LocalDB, password reset API |
| M3 | Phase 3 operational modules | **Core MVP slice done** | Tenancy, tickets, renewals, revenue, reports, persisted + derived audit |
| M4 | UI/API integration (MYR-401…415) | **Broad coverage** | See traceability map |
| M5 | Tests / CI / pilot pack | **Engineering ready** | 14 unit tests, `.github/workflows/ci.yml`, pilot checklist |

## Implemented slices (this prototype)

| Area | Task refs | Notes |
|------|-----------|--------|
| Enquiries + listing sync | MYR-318, MYR-325 | |
| Tenancies | MYR-335 | Close successful → active lease |
| Revenue | MYR-354–355, REV-002 | |
| Service tickets / renewals | MYR-341–346 | |
| Operational reports | MYR-356, RPT-001–003 | |
| Audit activity | MYR-136, MYR-212, MYR-307 | `AuditEvents` table + login/document/enquiry/ticket hooks |
| Password reset | MYR-115 | API + Angular OTP → reset (demo OTP `123456`) |
| Tenant leasing progress | MYR-156 | |
| Document binary upload (local) | MYR-315 | Azure Blob later |
| Dashboard KPIs | MYR-412 (partial) | Live API per role |

## Recommended next Speckit sprint

1. **MYR-176–178** — Run [five-role-prototype-walkthrough.md](./five-role-prototype-walkthrough.md); record feedback in [ui-feedback-log.md](./ui-feedback-log.md).
2. **Stakeholder sign-off** — `stakeholder-signoff-sheet.md` Phase 0/1 rows.
3. **MYR-514–515** — UI UAT + [uat-signoff-sheet.md](./uat-signoff-sheet.md); API: `five-role-uat-api.ps1`.
4. **MYR-601–607** — [pilot-scope-brief.md](./pilot-scope-brief.md) + [pilot-readiness-validation.ps1](./pilot-readiness-validation.ps1).
5. **Post-MVP** — Azure Blob documents; full `task.md` checkbox sync; expand E2E beyond MYR-507–509.

## UI exit gate (before further backend modules)

Stakeholders approve: journeys, fields, role visibility, prototype (task.md Phase 1 exit).