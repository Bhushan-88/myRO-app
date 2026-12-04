# Admin training quickstart (MYR-604)

30-minute session for MyStayRo Admin pilot users.

## Before session

- API + Angular running; `walkthrough-preflight.ps1` green  
- Account: `admin@mystayro.com` / `Demo@123` (rotate for pilot)

## Flow to demonstrate

| # | Topic | Route | Outcome |
|---|--------|-------|---------|
| 1 | Dashboard | `/admin` | KPIs + recent activity |
| 2 | Inventory / verification | `/admin/properties` | Approve listing → **Available** |
| 3 | Enquiry pipeline | `/admin/enquiries` | Status changes, police verification, assign self |
| 4 | Close lease | Same | **Closed — Successful** → tenancy + **Occupied** unit |
| 5 | Documents | `/admin/documents` | Approve/reject; download binary |
| 6 | Tickets | `/admin/tickets` | Assign, resolve |
| 7 | Renewals | `/admin/renewals` | 90/60/30 nudge, record outcome |
| 8 | Reports & revenue | `/admin/reports`, `/admin/revenue` | Operational + split |
| 9 | Audit | `/admin/audit` | Login, document, enquiry events |

## Reference

- Full script: [five-role-prototype-walkthrough.md](./five-role-prototype-walkthrough.md) (Admin section)  
- API explore: http://localhost:5091/scalar/v1  
- Support: log defects in [ui-feedback-log.md](./ui-feedback-log.md)