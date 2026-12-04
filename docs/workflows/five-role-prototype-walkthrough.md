# Five-role prototype walkthrough (MYR-176)

Use this script for stakeholder review of the **clickable MVP** at `http://localhost:4200` with API at `http://localhost:5091`.  
Password for all demo accounts: **`Demo@123`**.

Record feedback in [ui-feedback-log.md](./ui-feedback-log.md) (MYR-177). Navigation ↔ requirements: [screen-requirement-map.md](../traceability/screen-requirement-map.md) (MYR-178–179).

---

## Pre-flight

| Check | Pass? |
|-------|-------|
| Preflight: `docs/workflows/walkthrough-preflight.ps1` (health + smoke) | ☐ |
| OpenAPI (MYR-207): http://localhost:5091/scalar/v1 |
| Angular: `npm start` in `frontend/mystayro-web` | ☐ |
| Flowchart PDF open: `docs/workflows/MyStayRo_Application_Flowchart.pdf` | ☐ |

---

## 1. MyStayRo Admin — `admin@mystayro.com`

| Step | Route | What to validate | MYR |
|------|-------|------------------|-----|
| Dashboard KPIs + activity snippet | `/admin` | Live KPIs, quick links, recent activity | MYR-412 |
| Operational reports | `/admin/reports` | Inventory, leasing, workflow counts | MYR-356 |
| Revenue split | `/admin/revenue` | 60/40 vs 60/20/20 from active tenancies | MYR-354 |
| Enquiry → close successful | `/admin/enquiries` | Tenancy activation, unit **Occupied** | MYR-335 |
| Document review + download | `/admin/documents` | Approve/reject; file download if uploaded | MYR-129, MYR-315 |
| Service tickets | `/admin/tickets` | Assign / status | MYR-341–342 |
| Renewals | `/admin/renewals` | 90/60/30 window, extend lease | MYR-346 |
| Audit feed | `/admin/audit` | Derived activity timeline | MYR-136 |

---

## 2. VTP — `vtp@demo.com`

| Step | Route | What to validate | MYR |
|------|-------|------------------|-----|
| Dashboard | `/vtp` | Projects, pipeline, VTP revenue KPI | MYR-160 |
| Inventory | `/vtp/inventory` | Cross-project listings | MYR-161 |
| Leasing | `/vtp/leasing` | Enquiry list | MYR-162 |
| Service & ops summary | `/vtp/services` | RPT-001 style snapshot | MYR-356 |
| Revenue (VTP slice) | `/vtp/revenue` | Role-filtered VTP share | MYR-355 |

---

## 3. Flat owner — `owner@demo.com`

| Step | Route | What to validate | MYR |
|------|-------|------------------|-----|
| Dashboard | `/owner` | Property count, consent, scoped KPIs | MYR-140 |
| Listings | `/owner/properties` | Inventory + status | MYR-141 |
| Consent | `/owner/consent` | Active consent v1.2 | MYR-149 |
| Uploads | `/owner/uploads` | File upload (PDF/image) | MYR-143, MYR-315 |
| Enquiries | `/owner/enquiries` | Leads on owned units | MYR-145 |
| Renewals / services | `/owner/renewals`, `/owner/services` | Intent + tickets | MYR-147–148 |

---

## 4. Tenant — `tenant@demo.com`

| Step | Route | What to validate | MYR |
|------|-------|------------------|-----|
| Discover + filters | `/tenant/discover` | Search, enquire | MYR-321 |
| Documents | `/tenant/documents` | Upload linked to enquiry | MYR-155, MYR-315 |
| Leasing progress | `/tenant/leasing-progress` | Six-step milestone UI | MYR-156 |
| Tenancy / renewals / services | `/tenant/tenancy`, `/tenant/renewals`, `/tenant/services` | Post-close journey | MYR-157–158 |

**Happy path (admin-assisted):** discover → enquire → upload docs → admin document approve → police queue → close **Closed — Successful** → tenant sees tenancy + leasing step complete.

---

## 5. Society — `society@demo.com`

| Step | Route | What to validate | MYR |
|------|-------|------------------|-----|
| Dashboard | `/society` | Inventory, tenancies, society revenue KPI | MYR-163 |
| Inventory | `/society/inventory` | Read-only properties | MYR-164 |
| Tenancies | `/society/tenancies` | Active leases | MYR-164 |
| Revenue share | `/society/revenue` | Society slice (post-formation) | MYR-165 |
| Resident services | `/society/services` | Ticket summary first | MYR-165 |
| Reports | `/society/reports` | Approved operational snapshot | RPT-003 |

---

## Exit gate checklist (MYR-178)

| Criterion | Met? | Notes |
|-----------|------|-------|
| All five roles reach dashboard without error | ☐ | |
| Nav matches `nav.config.ts` and traceability map | ☐ | |
| No placeholder screens in role shells | ☐ | |
| Critical fields visible per spec §7 | ☐ | |
| Stakeholder sign-off on `stakeholder-signoff-sheet.md` Phase 1 row | ☐ | |

**Approver / date:** ___________________