# Phase 0 — Stakeholder sign-off pack (MYR-001–013)

**Purpose:** Close Speckit Phase 0 so UI/backend rules are **baselined**, not assumed.  
**Primary references:** `spec.md` §3.1, §12 · Application flowchart · `decision-log.md`  
**Meeting suggested:** 60–90 min with MyStayRo operations, VTP representative, Society representative (or proxy), and product owner.

---

## Agenda

| Time | Topic | Task IDs | Output |
|------|--------|----------|--------|
| 10 min | Walk flowchart: registration portal → five dashboards | MYR-001 | Confirmed journey map |
| 15 min | **Self-registration vs invitation** (focus) | MYR-003, D-001 | Approved policy |
| 15 min | **One role vs multiple roles / projects** (focus) | MYR-004, D-002 | Approved policy |
| 20 min | Consent, verification, enquiry, documents (batch) | MYR-005–010 | Recorded decisions |
| 10 min | Renewal, revenue, privacy, pilot | MYR-011–013 | Recorded or deferred |
| 10 min | Sign-off sheet completion | — | Gate M0 |

---

## MYR-001 — Requirement baseline (review checklist)

Confirm each artifact was reviewed in the meeting (initials / date in sign-off sheet).

- [ ] `docs/spec.md` (vision, roles, workflows, open decisions §12)
- [ ] `docs/plan.md` (UI-first, stack, phase gates)
- [ ] `docs/task.md` (MYR backlog)
- [ ] `docs/workflows/MyStayRo_Application_Flowchart.pdf`
- [ ] `docs/traceability/screen-requirement-map.md`
- [ ] Working prototype: `http://localhost:4200/` (member gateway + five portals)

---

## Focus decisions (must sign off)

### MYR-003 / D-001 — Who can self-register?

**Spec question (§12.1):** Which roles can self-register? Which require invitation or approval?

| Option | Policy | Pros | Cons |
|--------|--------|------|------|
| **A (recommended)** | Self-register: **Owner, Tenant** only. **Admin, VTP, Society**: invitation-only (admin-created or invite link). | Matches flowchart (“real estate client” public portal); limits abuse; aligns with current prototype. | VTP/Society need onboarding process from MyStayRo Admin. |
| B | All five roles self-register with Admin approval queue | Single registration UX | High fraud/review load; weak control for Admin/VTP |
| C | No self-register; all accounts provisioned | Maximum control | Poor tenant/owner UX; conflicts with public discovery journey |

**Baseline (approved 2026-12-03):** Option A — register UI shows owner/tenant only; API `AccountPolicy` + `AuthController`.

Full analysis: [D-001-self-registration.md](./D-001-self-registration.md)

---

### MYR-004 / D-002 — Multiple roles and project membership

**Spec questions (§3.1, §12.2):** Can one user hold multiple roles? Multiple projects?

| Dimension | Option 1 (recommended MVP) | Option 2 (future) |
|-----------|---------------------------|-------------------|
| Roles per user | **One role per account** | One login, role switcher after Admin grants secondary role |
| Project scope | User linked to **one primary project** (Owner/Tenant); Admin global; VTP/Society per assigned project(s) | Many-to-many `UserProject` with project picker in shell |

**Prototype today:** Option 1 — JWT carries single `role` claim; one dashboard per login.

**If Option 2 needed later:** Schema change `UserRoles`, shell project switcher — schedule post-MVP (MYR-306+).

Full analysis: [D-002-multi-role-and-project.md](./D-002-multi-role-and-project.md)

---

## Remaining MYR-005–013 (summary for sign-off meeting)

Record outcome in `decision-log.md` as **Approved**, **Approved with note**, or **Deferred** (with owner + target date).

| ID | Topic | Recommended MVP default (for discussion) |
|----|--------|------------------------------------------|
| MYR-005 | Owner consent | Versioned text v1.2; timestamp + purpose; withdrawal → admin review |
| MYR-006 | Verification | MyStayRo Admin only; statuses per spec §5.3 |
| MYR-007 | Rent bands | Project config by Admin; proposed rent within band |
| MYR-008 | Enquiry / owner approval | Admin leads; owner visibility on enquiries (owner approval **deferred**) |
| MYR-009 | Mandatory documents | ID + address (tenant); ownership/NOC (property) — list to legal |
| MYR-010 | Police / agreement | Manual status only; no external API |
| MYR-011 | Renewal notifications | Email/SMS **deferred**; in-app reminders in app first |
| MYR-012 | Facilitation fee | One month rent; society split date = recorded project event |
| MYR-013 | Privacy / pilot | 90-day pilot; UAT owners = five role reps |

---

## Sign-off authority

| Decision area | Suggested approver |
|---------------|-------------------|
| D-001, D-002 (account policy) | MyStayRo Product + Operations lead |
| Consent / privacy (MYR-005, MYR-013) | MyStayRo + legal |
| Revenue split (MYR-012) | MyStayRo + VTP + Society finance |
| VTP-specific process | VTP Group representative |
| Society visibility | Society managing committee proxy |

---

## Phase 0 exit gate

**Met when:**

1. D-001 and D-002 are **Approved** (or explicit deferral with dated action owner).  
2. All MYR-005–013 are **Approved** or **Deferred** with no blocker for first UI journeys.  
3. `decision-log.md` updated with sign-off dates.  
4. `docs/workflows/speckit-status.md` milestone **M0** marked complete.

**Next Speckit step after M0:** Phase 1 UI exit (MYR-176–178) — prototype review with same stakeholders.