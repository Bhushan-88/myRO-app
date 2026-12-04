# MyStayRo — Business decision log (MYR-002)

Speckit Phase 0 artifact. Update this file when stakeholders complete  
`stakeholder-signoff-sheet.md` (especially **D-001** and **D-002**).

**Sign-off pack:** [phase-0-signoff-pack.md](./phase-0-signoff-pack.md)  
**Detail:** [D-001-self-registration.md](./D-001-self-registration.md) · [D-002-multi-role-and-project.md](./D-002-multi-role-and-project.md)

---

## Status key

| Status | Meaning |
|--------|---------|
| **Proposed** | Engineering default for prototype; not baselined |
| **Approved** | Stakeholder sign-off recorded |
| **Deferred** | Blocked; owner + target date in Part D of sign-off sheet |

---

## Decision register

| ID | MYR | Topic | Rule (baselined) | Status | Approved by / date | Impact |
|----|-----|--------|------------------|--------|-------------------|--------|
| D-001 | MYR-003 | Self-registration | **Option A:** **Owner, Tenant** self-register + OTP; **Admin, VTP, Society** invitation-only (admin-provisioned) | **Approved** | Stakeholder baseline — 2026-12-03 | AUTH-002, MYR-112, MYR-118, `AuthController`, register UI |
| D-002 | MYR-004 | Multi-role / project | **Option 1:** one role per account; single primary project scope (MVP) | **Approved** | Stakeholder baseline — 2026-12-03 | JWT `role`; no `UserRoles` in MVP |
| D-003 | MYR-011 (partial) | OTP channel | Email/mobile OTP; dev uses `123456` | Approved for dev | Eng 2026-12-03 | AUTH-003 |
| D-004 | MYR-005 | Owner consent | Version **1.2** text in `ConsentPolicy`; DB record; withdrawal → admin review | **Approved (dev baseline)** | Eng 2026-12-03 | OWN-002–003, MYR-124 API |
| D-005 | MYR-006 | Listing verification | MyStayRo Admin; statuses spec §5.3; **no publish without Active consent** | **Approved (dev)** | Eng 2026-12-03 | PROP-008, OwnerPropertiesController |
| D-006 | MYR-008 | Tenant enquiry | Tenant enquires; Admin manages; owner approval **deferred** | Proposed | — | TEN-004 |
| D-007 | MYR-009–010 | Docs / police / agreement | Manual tracking; no gov / e-sign MVP | Proposed | — | §4.2 exclusions |
| D-008 | MYR-012 | Revenue split | 60/40 pre-society; 60/20/20 post; fee = 1 month rent | Proposed | — | REV-002 |
| D-009 | — | Dev database | SQL Server LocalDB `MyStayRo` | Approved for dev | Eng 2026-12-03 | MYR-213 |
| D-010 | MYR-201 | Stack | Angular 19, .NET 10 API, EF, JWT | Approved for dev | Eng 2026-12-03 | plan §2 |

---

## D-001 policy detail (approved)

| Role | Self-register? | Provisioned by |
|------|----------------|----------------|
| Flat Owner | Yes | Registration portal + OTP |
| Tenant | Yes | Registration portal + OTP |
| MyStayRo Admin | No | MyStayRo super-admin / IT (invite) |
| VTP / Builder | No | MyStayRo Admin invite |
| Society | No | MyStayRo Admin invite (per project) |

**Code references:** `user-role.ts` (`SELF_REGISTER_ROLES` / `INVITE_ONLY_ROLES`), `AuthController` `InviteOnlyRoles`, register screen (owner/tenant only).  
**Documentation:** [MYR-118-role-provisioning.md](./MYR-118-role-provisioning.md)

---

## MYR-001–013 tracking

| Task | Description | Phase 0 status |
|------|-------------|----------------|
| MYR-001 | Review spec, plan, task, flowchart | **Ready** — use checklist in sign-off pack |
| MYR-002 | This decision log | **Done** |
| MYR-003 | Self-registration | **Done** — D-001 Option A approved |
| MYR-004 | Multi-role / project | **Done** — D-002 Option 1 approved |
| MYR-005 | Consent | Discuss in meeting; draft v1.2 in UI |
| MYR-006 | Verification | Align with D-005 |
| MYR-007 | Rent bands | Admin-configured bands |
| MYR-008 | Enquiry workflow | Admin-led; owner approve tenant = defer |
| MYR-009 | Mandatory documents | Legal to confirm list |
| MYR-010 | Police / agreement | Manual status |
| MYR-011 | Renewal channels | In-app first; SMS/email defer |
| MYR-012 | Facilitation fee | Align with D-008 |
| MYR-013 | Privacy / pilot / UAT | Define pilot owner + UAT reps at sign-off |

---

## Change history

| Date | Author | Change |
|------|--------|--------|
| 2026-12-03 | Engineering | Initial log + Phase 0 pack |
| 2026-12-03 | Stakeholder | **D-001 Option A approved** (MYR-003 closed) |
| 2026-12-03 | Stakeholder | **D-002 Option 1 approved** (MYR-004 closed) |
| 2026-12-03 | Engineering | **MYR-123** admin user provisioning API + UI (supports D-001 invites) |