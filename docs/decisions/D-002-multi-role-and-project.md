# D-002 / MYR-004 — Multiple roles and project membership

**Status:** **Approved — Option 1 (MVP)** (2026-12-03)  
**Spec:** §3.1, §12 items 2  

## Approved policy

| Rule | Baseline |
|------|----------|
| Roles per user | **One role per account** (separate login if someone is both owner and tenant) |
| JWT / session | Single `role` claim |
| Multi-project | Owner may hold multiple properties **in one project**; cross-project ownership deferred |

## Decision record

| Field | Value |
|-------|--------|
| **Roles per user** | ☑ One role per account (Option 1) |
| **Multi-project** | ☑ Single primary project scope (defer many-to-many) |
| **Approved by** | Stakeholder baseline (MYR-004) |
| **Date** | 2026-12-03 |

## Implementation

- `AppUser.Role` (no `UserRoles` table in MVP)
- Post-MVP: Option 2 → `UserRoles`, role switcher (document in backlog)