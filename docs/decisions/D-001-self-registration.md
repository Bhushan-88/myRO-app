# D-001 / MYR-003 — Self-registration and invitation policy

**Status:** **Approved — Option A** (2026-12-03)  
**Spec:** §3.1 Role and account policy, §12 item 1  
**Requirements:** AUTH-002, registration screens MYR-112, MYR-118  

## Approved policy (Option A)

| Role | Self-register in portal? | Provisioned by |
|------|--------------------------|----------------|
| **Flat Owner** | Yes | Self + OTP → activate |
| **Tenant** | Yes | Self + OTP → activate |
| **MyStayRo Admin** | No | Invitation / admin-created account |
| **VTP / Builder** | No | MyStayRo Admin invite |
| **Society** | No | MyStayRo Admin invite (per project) |

## Decision record

| Field | Value |
|-------|--------|
| **Chosen option** | ☑ **A** — Owner & Tenant self-register; Admin, VTP, Society invitation-only |
| **Approved by** | Stakeholder baseline (MYR-003) |
| **Date** | 2026-12-03 |
| **Notes** | Aligns with application flowchart public registration portal; enforced in API and UI. |

## Implementation

See [MYR-118-role-provisioning.md](./MYR-118-role-provisioning.md).

**Follow-up (not blocking MVP UI):** Admin “Create user & send invite” screen (MYR-123).