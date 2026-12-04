# Screen & flow traceability (MYR-179)

Maps **flowchart portals** → **routes** → **spec / task IDs**.

## Shared — Registration & login (flowchart top)

| Flowchart step | Route | Task IDs | Spec |
|----------------|-------|----------|------|
| Registration portal | `/` (member gateway) | MYR-110 | AUTH-001 |
| OTP verification | `/auth/otp` | MYR-113 | AUTH-003 |
| New vs existing member | `/` choices | MYR-112 | §5.1 |
| New member registration | `/auth/register` | MYR-112 | AUTH-002 |
| Create password / activate | `/auth/activate` | MYR-114 | AUTH-004 |
| Existing member login | `/login` | MYR-111 | AUTH-005 |
| Forgot / reset password | `/auth/forgot-password`, `/auth/reset-password` | MYR-115–116 | AUTH-007 |
| Role dashboard routing | `/{role}` | MYR-403 | AUTH-008 |

## VTP portal (flowchart: VTP login → dashboard)

| Feature (flowchart) | Route | Task |
|---------------------|-------|------|
| Dashboard overview | `/vtp` | MYR-160 |
| Projects/buildings | `/vtp/projects` | MYR-161 |
| Inventory summary | `/vtp/inventory` | MYR-161 |
| Leasing progress | `/vtp/leasing` | MYR-162 |
| Service summary | `/vtp/services` | MYR-162 |
| Revenue reports | `/vtp/revenue` | MYR-162 |

## MyStayRo Admin portal

| Feature (flowchart) | Route | Task |
|---------------------|-------|------|
| Dashboard & KPIs | `/admin` | MYR-120 |
| Users & permissions | `/admin/users` | MYR-123 |
| Owner consent queue | `/admin/consent` | MYR-124 |
| Projects/buildings | `/admin/projects` | MYR-121–122 |
| Property inventory | `/admin/properties` | MYR-125 |
| Listing verification | `/admin/verification` | MYR-126 |
| Rent bands | `/admin/rent-bands` | MYR-127 |
| Enquiries/leads | `/admin/enquiries` | MYR-128 |
| Document review | `/admin/documents` | MYR-129 |
| Police verification | `/admin/police-verification` | MYR-130 |
| Agreement & handover | `/admin/leasing` | MYR-131 |
| Tenancies | `/admin/tenancies` | MYR-132 |
| Service tickets | `/admin/tickets` | MYR-133 |
| Renewals | `/admin/renewals` | MYR-134 |
| Revenue | `/admin/revenue` | MYR-354 |
| Operational reports | `/admin/reports` | MYR-356 |
| Audit & activity | `/admin/audit` | MYR-136 |

## Flat Owner portal

| Feature (flowchart) | Route | Task |
|---------------------|-------|------|
| Dashboard | `/owner` | MYR-140 |
| My properties | `/owner/properties` | MYR-141 |
| Create/edit listing | `/owner/listing/new` | MYR-142 |
| Upload docs/photos | `/owner/uploads` | MYR-143, MYR-315 |
| Enquiries | `/owner/enquiries` | MYR-145 |
| Consent / withdraw service | `/owner/consent` | MYR-149 |
| Renewal alerts | `/owner/renewals` | MYR-147 |
| Service requests | `/owner/services` | MYR-148 |
| Tenancy detail | `/owner/tenancy` | MYR-146 |

## Tenant portal

| Feature (flowchart) | Route | Task |
|---------------------|-------|------|
| Browse / discover | `/tenant/discover` | MYR-150–152 |
| Enquiry/application | `/tenant/enquiry/:id` | MYR-153 |
| My enquiries | `/tenant/enquiries` | MYR-154 |
| Document upload/status | `/tenant/documents` | MYR-155, MYR-315 |
| Leasing & verification progress | `/tenant/leasing-progress` | MYR-156 |
| Active tenancy | `/tenant/tenancy` | MYR-157 |
| Service requests | `/tenant/services` | MYR-158 |
| Renewals | `/tenant/renewals` | MYR-134 (tenant view) |

## Society portal

| Feature (flowchart) | Route | Task |
|---------------------|-------|------|
| Dashboard | `/society` | MYR-163 |
| Inventory & leasing | `/society/inventory` | MYR-164 |
| Tenancy/process status | `/society/tenancies` | MYR-164 |
| Revenue share | `/society/revenue` | MYR-165 |
| Service / resident experience | `/society/services` | MYR-165 |
| Reports | `/society/reports` | MYR-165 |