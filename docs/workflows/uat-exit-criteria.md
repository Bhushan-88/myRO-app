# UAT exit criteria (MYR-514–515)

Use after **MYR-176** walkthrough; complements UI review with repeatable API checks.

## Automated (engineering)

| Script | Purpose |
|--------|---------|
| `walkthrough-preflight.ps1` | Health + admin smoke |
| `five-role-uat-api.ps1` | Each role: login + role-critical GET endpoints |
| `dotnet test backend/MyStayRo.Api.Tests` | Rules + integration (MYR-507–509) |

All must pass with API on `http://localhost:5091`.

## Manual (stakeholders)

Per role, confirm on **http://localhost:4200** (see [five-role-prototype-walkthrough.md](./five-role-prototype-walkthrough.md)):

| Role | Must validate |
|------|----------------|
| Admin | Close enquiry → tenancy; document download; audit shows login/upload |
| VTP | Operational + revenue views match expectations |
| Owner | Upload on `/owner/uploads`; enquiries scoped |
| Tenant | Discover → enquire; documents; leasing progress milestones |
| Society | Tenancies list; society revenue slice; reports |

Log defects in [ui-feedback-log.md](./ui-feedback-log.md).

## MYR-515 — exit

- [ ] No **P0** items open in feedback log  
- [ ] **P1** items triaged (fix now vs post-MVP)  
- [ ] `five-role-uat-api.ps1` green  
- [ ] Sign-off row on [uat-signoff-sheet.md](./uat-signoff-sheet.md)

**UAT lead / date:** ___________________