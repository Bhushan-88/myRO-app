# Pilot scope brief (MYR-601)

Complete before production/pilot hosting. Keeps engineering scope aligned with business.

## Pilot identity

| Field | Value |
|-------|--------|
| Pilot name | |
| Society / project | Green Valley Residency (demo) → *replace with live project* |
| Geography | |
| Start date | |
| End date (target 90 days per MYR-013) | |
| Programme owner | |
| UAT / role representatives | Admin, VTP, Society, Owner, Tenant (one each) |

## In scope (MVP build)

- Five-role portals, enquiry → tenancy, documents (local storage), police verification fields  
- Revenue split (pre/post society formation), service tickets, renewals, operational reports  
- Audit feed (derived + persisted), password reset (demo OTP in dev only)

## Out of scope for pilot

- Azure Blob documents, email/SMS OTP, owner approval on every enquiry (D-006 deferred)  
- Multi-role per account, cross-project owner portfolio beyond seeded demo

## Success measures

| Measure | Target |
|---------|--------|
| `pilot-readiness-validation.ps1` | Green on release candidate |
| `five-role-uat-api.ps1` | Green |
| Open P0 defects | 0 at go-live |
| Admin-led leasing closes | ≥ 1 successful close in pilot fortnight |

## Approvals

| Role | Name | Signature | Date |
|------|------|-----------|------|
| MyStayRo operations | | | |
| Society committee | | | |
| Engineering (readiness) | | | |