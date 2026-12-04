# MyStayRo -- Project Task Breakdown

> **Document:** `task.md`\
> **Purpose:** Actionable implementation backlog for UI-first,
> backend-second delivery\
> **Status:** Initial backlog -- prioritisation and owners to be
> confirmed

------------------------------------------------------------------------

## Implementation progress (Speckit sync)

> Auto-summary for `C:\project1\myRO` — see `docs/workflows/speckit-status.md` for gate detail.

- **MYR-202** repository structure: done (`docs/`, `frontend/`, `backend/`, `.specify/`)
- **Phase 1 UI:** auth MYR-110–116; five role shells — **no placeholder routes**; walkthrough `docs/workflows/five-role-prototype-walkthrough.md` + `/prototype-walkthrough`
- **Phase 2 (partial):** MYR-203–206, MYR-213–215; **MYR-207** OpenAPI + Scalar UI (`/scalar/v1`, dev only)
- **Phase 3 (core MVP):** tenancies, tickets, renewals, revenue MYR-354, reports MYR-356, audit MYR-136 + **MYR-212/307** (`AuditEvents`), leasing progress MYR-156, doc upload MYR-315
- **Phase 4:** MYR-401–415 largely wired — dashboards live per role (MYR-412 partial); profile MYR-507 partial
- **Auth hardening:** MYR-115 password reset (API + Angular); demo OTP `123456`
- **Quality:** 17× `dotnet test` (incl. MYR-507–509 `ApiIntegrationTests`), CI `.github/workflows/ci.yml`, `docs/workflows/run-all-validation.ps1`, `pilot-readiness-checklist.md`
- **Phase 0:** MYR-007–013 on sign-off sheet; **MYR-176 ready** — stakeholder review pending
- **UAT pack (MYR-514–515):** `five-role-uat-api.ps1`, `uat-exit-criteria.md`, `uat-signoff-sheet.md`; wired into `walkthrough-preflight.ps1`
- **Pilot pack (MYR-601–605):** `pilot-readiness-validation.ps1`, `pilot-data-snapshot.ps1`, `pilot-scope-brief.md`, `docs/operations/localdb-backup-restore.md`, `appsettings.Production.example.json`, `backend/MyStayRo.Api/Dockerfile`, `docs/deployment/pilot-docker.md`
- **MYR-602 (partial):** `AuthOptions` — demo OTP only when `Auth:UseDemoOtp` (dev); production template disables leak
- **MYR-604:** `admin-training-quickstart.md` · **local start:** `scripts/start-mvp-local.ps1`
- **Open (human):** Signatures on stakeholder + UAT sheets; MYR-177 feedback; MYR-178 exit approval; MYR-601–607 pilot

## How to use this backlog

-   Task IDs are stable references.
-   `P0` = required before the first usable release/design gate.
-   `P1` = important for the first operational release.
-   `P2` = follow-up or dependent on business approval.
-   `Blocked` means a business decision or external dependency must be
    resolved.
-   Checkboxes are intentionally unchecked; no work is represented as
    completed.
-   Complete the UI tasks and obtain approval before starting backend
    feature implementation.

## Phase 0 -- Business Validation and Project Setup

### 0.1 Requirement baseline

-   [ ] **MYR-001 \[P0\]** Review `spec.md`, `plan.md`, `task.md` and
    source flowchart with stakeholders.
-   [ ] **MYR-002 \[P0\]** Create a business decision log with owner,
    decision, date and impact. → **Done:** `docs/decisions/decision-log.md` (formal approval pending sign-off sheet)
-   [x] **MYR-003 \[P0\]** Confirm which roles can self-register and
    which require invitation/approval. → **Approved:** D-001 Option A (2026-12-03)
-   [x] **MYR-004 \[P0\]** Confirm whether users can have multiple roles
    or project memberships. → **Approved:** D-002 Option 1 (2026-12-03)
-   [ ] **MYR-005 \[P0\]** Confirm owner consent wording, evidence and
    withdrawal rules.
-   [ ] **MYR-006 \[P0\]** Confirm property verification authority and
    listing status transitions.
-   [ ] **MYR-007 \[P0\]** Confirm rent-band rules and final rent
    approval/negotiation.
-   [ ] **MYR-008 \[P0\]** Confirm tenant enquiry and owner
    tenant-approval workflow.
-   [ ] **MYR-009 \[P0\]** Confirm required tenant/property documents
    and review responsibilities.
-   [ ] **MYR-010 \[P0\]** Confirm police-verification and agreement
    processes; identify any integration.
-   [ ] **MYR-011 \[P0\]** Confirm renewal recipients, initiation owner
    and notification channels.
-   [ ] **MYR-012 \[P0\]** Confirm facilitation-fee basis, Society
    formation effective date and revenue settlement rules.
-   [ ] **MYR-013 \[P0\]** Confirm privacy, retention, pilot scope and
    UAT stakeholders.

**Exit gate:** P0 decisions affecting first UI journeys are documented
or explicitly deferred.

## Phase 1 -- UI/UX Design

### 1.1 Design system and application shell

-   [ ] **MYR-101 \[P0\]** Define brand/design tokens: colours,
    typography, spacing, borders, shadows and icon style.
-   [ ] **MYR-102 \[P0\]** Define reusable buttons, inputs, selects,
    tables, cards, tabs, modals and status indicators.
-   [ ] **MYR-103 \[P0\]** Define responsive grid and supported screen
    breakpoints.
-   [ ] **MYR-104 \[P0\]** Design shared application shell: header,
    role-aware navigation, breadcrumbs and profile menu.
-   [ ] **MYR-105 \[P0\]** Define common loading, empty, error, success,
    access-denied and session-expired states.
-   [ ] **MYR-106 \[P1\]** Define accessibility patterns: keyboard flow,
    focus, labels, contrast and validation announcements.

### 1.2 Authentication screens

-   [ ] **MYR-110 \[P0\]** Design landing/service introduction page.
-   [ ] **MYR-111 \[P0\]** Design login screen.
-   [ ] **MYR-112 \[P0\]** Design registration form and role selection.
-   [ ] **MYR-113 \[P0\]** Design email/mobile OTP verification.
-   [ ] **MYR-114 \[P0\]** Design create-password and account-activation
    screen.
-   [ ] **MYR-115 \[P0\]** Design forgot-password screen.
-   [ ] **MYR-116 \[P0\]** Design reset-password screen.
-   [ ] **MYR-117 \[P1\]** Design profile/account settings.
-   [ ] **MYR-118 \[P1\]** Document role provisioning and registration
    variants.

### 1.3 MyStayRo Admin dashboard

-   [ ] **MYR-120 \[P0\]** Design Admin overview dashboard and KPI
    cards.
-   [ ] **MYR-121 \[P0\]** Design project list, create/edit and project
    detail.
-   [ ] **MYR-122 \[P0\]** Design building/wing list and detail.
-   [ ] **MYR-123 \[P0\]** Design user and role management.
-   [ ] **MYR-124 \[P0\]** Design owner onboarding and consent
    queue/detail.
-   [ ] **MYR-125 \[P0\]** Design property inventory list and filters.
-   [ ] **MYR-126 \[P0\]** Design property detail and listing
    verification review.
-   [ ] **MYR-127 \[P1\]** Design rent-band configuration.
-   [ ] **MYR-128 \[P0\]** Design tenant enquiry/lead queue and detail.
-   [ ] **MYR-129 \[P1\]** Design document review workspace.
-   [ ] **MYR-130 \[P1\]** Design police-verification status view.
-   [ ] **MYR-131 \[P1\]** Design agreement and handover tracking.
-   [ ] **MYR-132 \[P1\]** Design tenancy list and detail.
-   [ ] **MYR-133 \[P1\]** Design service-ticket queue and detail.
-   [ ] **MYR-134 \[P1\]** Design renewal queue/calendar.
-   [ ] **MYR-135 \[P1\]** Design revenue configuration, allocation and
    reports.
-   [ ] **MYR-136 \[P2\]** Design audit/activity view.

### 1.4 Flat Owner dashboard

-   [ ] **MYR-140 \[P0\]** Design Owner dashboard.
-   [ ] **MYR-141 \[P0\]** Design My Properties list and property
    detail.
-   [ ] **MYR-142 \[P0\]** Design create/edit property listing.
-   [ ] **MYR-143 \[P0\]** Design photo/document upload and upload
    states.
-   [ ] **MYR-144 \[P0\]** Design listing verification status and admin
    remarks.
-   [ ] **MYR-145 \[P1\]** Design enquiries and shortlisted tenant
    details.
-   [ ] **MYR-146 \[P1\]** Design tenancy/agreement detail.
-   [ ] **MYR-147 \[P1\]** Design renewal alerts.
-   [ ] **MYR-148 \[P1\]** Design service request screens.
-   [ ] **MYR-149 \[P0\]** Design consent view and withdrawal request.

### 1.5 Tenant dashboard

-   [ ] **MYR-150 \[P0\]** Design property discovery page.
-   [ ] **MYR-151 \[P0\]** Design search filters and results.
-   [ ] **MYR-152 \[P0\]** Design property detail page.
-   [ ] **MYR-153 \[P0\]** Design enquiry/application form and
    confirmation.
-   [ ] **MYR-154 \[P1\]** Design My Enquiries/Application status.
-   [ ] **MYR-155 \[P1\]** Design document upload and status.
-   [ ] **MYR-156 \[P1\]** Design agreement/verification progress.
-   [ ] **MYR-157 \[P1\]** Design active tenancy view.
-   [ ] **MYR-158 \[P1\]** Design service request creation and tracking.

### 1.6 VTP and Society dashboards

-   [ ] **MYR-160 \[P1\]** Design VTP overview dashboard.
-   [ ] **MYR-161 \[P1\]** Design VTP project/building and inventory
    summary.
-   [ ] **MYR-162 \[P1\]** Design VTP leasing progress and
    service/revenue reports.
-   [ ] **MYR-163 \[P1\]** Design Society overview dashboard.
-   [ ] **MYR-164 \[P1\]** Design Society inventory, leasing and tenancy
    status.
-   [ ] **MYR-165 \[P1\]** Design Society revenue-share and service
    summary.

### 1.7 Prototype and UI sign-off

-   [ ] **MYR-170 \[P0\]** Create clickable prototype for owner
    registration and consent.
-   [ ] **MYR-171 \[P0\]** Create clickable prototype for Admin property
    verification.
-   [ ] **MYR-172 \[P0\]** Create clickable prototype for tenant search
    and enquiry.
-   [ ] **MYR-173 \[P1\]** Create clickable prototype for
    document/agreement/handover tracking.
-   [ ] **MYR-174 \[P1\]** Create clickable prototype for tenancy,
    service request and renewal.
-   [ ] **MYR-175 \[P1\]** Create clickable prototype for revenue and
    stakeholder reports.
-   [ ] **MYR-176 \[P0\]** Review prototype with representatives of all
    five roles.
-   [ ] **MYR-177 \[P0\]** Record UI feedback and update designs.
-   [ ] **MYR-178 \[P0\]** Approve screen inventory, navigation, fields,
    states and role visibility matrix.
-   [ ] **MYR-179 \[P0\]** Map every designed screen/action to `spec.md`
    requirement IDs.

**UI exit gate:** Stakeholders approve key journeys, screen fields, role
access and prototype before backend feature work begins.

## Phase 2 -- Technical Foundation

### 2.1 Architecture and repository

-   [ ] **MYR-201 \[P0\]** Confirm final technology versions and hosting
    decisions.
-   [ ] **MYR-202 \[P0\]** Create repository and agreed folder
    structure.
-   [ ] **MYR-203 \[P0\]** Create Angular frontend workspace.
-   [ ] **MYR-204 \[P0\]** Create .NET Web API solution.
-   [ ] **MYR-205 \[P0\]** Establish environment configuration for
    local/development/test.
-   [ ] **MYR-206 \[P0\]** Define API conventions, versioning and error
    response format.
-   [ ] **MYR-207 \[P0\]** Configure OpenAPI/Swagger.
-   [ ] **MYR-208 \[P0\]** Configure logging, exception handling and
    correlation IDs.
-   [ ] **MYR-209 \[P0\]** Configure automated build and test pipeline.

### 2.2 Database and security foundation

-   [ ] **MYR-210 \[P0\]** Convert logical entities into an approved
    ERD.
-   [ ] **MYR-211 \[P0\]** Define primary keys, foreign keys, unique
    constraints and indexes.
-   [ ] **MYR-212 \[P0\]** Define audit fields and soft-delete/retention
    approach where appropriate.
-   [ ] **MYR-213 \[P0\]** Create SQL Server database and initial EF
    Core migration.
-   [ ] **MYR-214 \[P0\]** Implement authentication foundation.
-   [ ] **MYR-215 \[P0\]** Implement role and policy-based
    authorisation.
-   [ ] **MYR-216 \[P0\]** Define secure private document storage
    approach.
-   [ ] **MYR-217 \[P1\]** Define secret management and deployment
    configuration.
-   [ ] **MYR-218 \[P1\]** Create unit and integration test projects.

## Phase 3 -- Backend APIs and Business Modules

### 3.1 Identity and access

-   [ ] **MYR-301 \[P0\]** Implement registration endpoint.
-   [ ] **MYR-302 \[P0\]** Implement email/mobile OTP issue and
    verification abstraction.
-   [ ] **MYR-303 \[P0\]** Implement account activation.
-   [ ] **MYR-304 \[P0\]** Implement login and token/session lifecycle.
-   [ ] **MYR-305 \[P0\]** Implement forgot-password and reset-password
    workflow.
-   [ ] **MYR-306 \[P0\]** Implement role assignment and role-aware user
    profile.
-   [ ] **MYR-307 \[P0\]** Add authentication and security audit events.
-   [ ] **MYR-308 \[P0\]** Test cross-role and unauthorised API access.

### 3.2 Project, owner and property

-   [ ] **MYR-310 \[P0\]** Implement project APIs.
-   [ ] **MYR-311 \[P0\]** Implement building/wing APIs.
-   [ ] **MYR-312 \[P0\]** Implement owner profile APIs.
-   [ ] **MYR-313 \[P0\]** Implement consent record and withdrawal APIs.
-   [ ] **MYR-314 \[P0\]** Implement property create/read/update APIs.
-   [ ] **MYR-315 \[P0\]** Implement property photo/document metadata
    and secure upload flow.
-   [ ] **MYR-316 \[P1\]** Implement rent-band configuration and lookup.
-   [ ] **MYR-317 \[P0\]** Implement listing verification, approval,
    rejection and remarks.
-   [ ] **MYR-318 \[P0\]** Implement listing status transition rules.
-   [ ] **MYR-319 \[P0\]** Test owner-level record isolation.

### 3.3 Tenant discovery and enquiry

-   [ ] **MYR-320 \[P0\]** Implement available-property search/list API.
-   [ ] **MYR-321 \[P1\]** Implement approved search filters and
    sorting.
-   [ ] **MYR-322 \[P0\]** Implement property detail API for tenant
    discovery.
-   [ ] **MYR-323 \[P0\]** Implement tenant profile API.
-   [ ] **MYR-324 \[P0\]** Implement enquiry/application submission.
-   [ ] **MYR-325 \[P0\]** Implement Admin enquiry list, assignment and
    status updates.
-   [ ] **MYR-326 \[P1\]** Implement enquiry history and closure
    outcome.

### 3.4 Leasing documents and workflow

-   [ ] **MYR-330 \[P0\]** Implement secure document metadata and access
    control.
-   [ ] **MYR-331 \[P1\]** Implement document review status and remarks.
-   [ ] **MYR-332 \[P1\]** Implement police-verification workflow
    tracking.
-   [ ] **MYR-333 \[P1\]** Implement agreement status and document
    reference.
-   [ ] **MYR-334 \[P1\]** Implement handover tracking.
-   [ ] **MYR-335 \[P0\]** Implement tenancy activation and date
    validation.

### 3.5 Tenancy, service and renewal

-   [ ] **MYR-340 \[P0\]** Implement tenancy list/detail and history.
-   [ ] **MYR-341 \[P1\]** Implement service-ticket creation.
-   [ ] **MYR-342 \[P1\]** Implement ticket assignment, status updates
    and closure.
-   [ ] **MYR-343 \[P1\]** Implement upcoming-expiry query.
-   [ ] **MYR-344 \[P1\]** Implement 90/60/30-day reminder generation.
-   [ ] **MYR-345 \[P1\]** Prevent duplicate reminder generation.
-   [ ] **MYR-346 \[P1\]** Implement renewal and non-renewal outcomes.
-   [ ] **MYR-347 \[P1\]** Recalculate reminders when tenancy dates
    change.

### 3.6 Revenue and reporting

-   [ ] **MYR-350 \[P1\]** Implement project Society-formation status
    and effective date.
-   [ ] **MYR-351 \[P1\]** Implement facilitation-fee calculation based
    on approved rule.
-   [ ] **MYR-352 \[P1\]** Implement 60/40 and 60/20/20 allocation
    logic.
-   [ ] **MYR-353 \[P1\]** Store allocation calculation details and
    audit history.
-   [ ] **MYR-354 \[P1\]** Implement Admin revenue report.
-   [ ] **MYR-355 \[P1\]** Implement VTP and Society role-specific
    reports.
-   [ ] **MYR-356 \[P1\]** Implement inventory, leasing and operational
    summary APIs.
-   [ ] **MYR-357 \[P2\]** Implement agreed KPI definitions and trend
    reports.

## Phase 4 -- Frontend Implementation and API Integration

-   [ ] **MYR-401 \[P0\]** Implement shared Angular design system and
    application shell.
-   [ ] **MYR-402 \[P0\]** Implement login, registration, OTP and
    password reset screens.
-   [ ] **MYR-403 \[P0\]** Implement role-aware route guards and
    navigation.
-   [ ] **MYR-404 \[P0\]** Implement Admin project/building screens.
-   [ ] **MYR-405 \[P0\]** Implement owner consent and property
    onboarding screens.
-   [ ] **MYR-406 \[P0\]** Implement Admin listing verification screens.
-   [ ] **MYR-407 \[P0\]** Implement tenant property discovery and
    detail screens.
-   [ ] **MYR-408 \[P0\]** Implement tenant enquiry and Admin lead
    screens.
-   [ ] **MYR-409 \[P1\]** Implement document and leasing workflow
    screens.
-   [ ] **MYR-410 \[P1\]** Implement tenancy and service-ticket screens.
-   [ ] **MYR-411 \[P1\]** Implement renewal screens and reminder
    display.
-   [ ] **MYR-412 \[P1\]** Implement revenue and reporting dashboards.
-   [ ] **MYR-413 \[P1\]** Implement VTP and Society dashboards.
-   [ ] **MYR-414 \[P0\]** Replace mock data for completed journeys with
    API integration.
-   [ ] **MYR-415 \[P0\]** Verify loading, empty, validation, error and
    access-denied states.
-   [ ] **MYR-416 \[P1\]** Complete responsive and accessibility review.

## Phase 5 -- Testing and UAT

-   [ ] **MYR-501 \[P0\]** Create test cases from functional requirement
    IDs.
-   [ ] **MYR-502 \[P0\]** Test registration, OTP, login and reset.
-   [ ] **MYR-503 \[P0\]** Test role routing and server-side
    authorisation.
-   [ ] **MYR-504 \[P0\]** Test owner consent, withdrawal and listing
    eligibility.
-   [ ] **MYR-505 \[P0\]** Test property verification and publication.
-   [ ] **MYR-506 \[P0\]** Test tenant discovery and enquiry lifecycle.
-   [ ] **MYR-507 \[P1\]** Test document upload, access and review.
-   [ ] **MYR-508 \[P1\]** Test police verification, agreement and
    handover tracking.
-   [ ] **MYR-509 \[P1\]** Test tenancy and service-ticket lifecycle.
-   [ ] **MYR-510 \[P1\]** Test 90/60/30 reminders and duplicate
    prevention.
-   [ ] **MYR-511 \[P1\]** Test revenue split before and after Society
    formation.
-   [ ] **MYR-512 \[P0\]** Test cross-owner and cross-tenant data
    isolation.
-   [ ] **MYR-513 \[P1\]** Test audit logging and privacy/retention
    rules.
-   [ ] **MYR-514 \[P0\]** Conduct UAT with all five stakeholder roles.
-   [ ] **MYR-515 \[P0\]** Resolve critical UAT defects and obtain
    sign-off.

## Phase 6 -- Pilot and Release

-   [ ] **MYR-601 \[P0\]** Confirm pilot project, participants, dates
    and success measures.
-   [ ] **MYR-602 \[P0\]** Prepare production configuration and secrets.
-   [ ] **MYR-603 \[P0\]** Load/validate approved project, building and
    property data.
-   [ ] **MYR-604 \[P0\]** Train MyStayRo Admin users.
-   [ ] **MYR-605 \[P0\]** Execute release readiness and security
    checklist.
-   [ ] **MYR-606 \[P0\]** Obtain business go/no-go approval.
-   [ ] **MYR-607 \[P1\]** Monitor pilot KPIs, issues and user feedback.
-   [ ] **MYR-608 \[P1\]** Review pilot outcomes and prioritise
    improvements.

------------------------------------------------------------------------

## Milestones and Gates

  -----------------------------------------------------------------------
  Milestone                           Completion evidence
  ----------------------------------- -----------------------------------
  M0 -- Requirements baseline         Key business decisions and MVP
                                      scope recorded

  M1 -- UI design approved            Screen inventory, role navigation
                                      and prototype signed off

  M2 -- Backend foundation ready      Solution, database, auth, API
                                      conventions and pipeline working

  M3 -- Core workflow APIs ready      Owner/property, verification,
                                      tenant enquiry and leasing APIs
                                      tested

  M4 -- UI/API core integration       Owner-to-tenant enquiry journey
                                      works end-to-end

  M5 -- Operational workflows ready   Tenancy, support, renewal and
                                      revenue features tested

  M6 -- UAT approved                  Five roles validate agreed
                                      acceptance criteria

  M7 -- Pilot ready                   Configuration, data, training and
                                      release approval complete
  -----------------------------------------------------------------------

## Suggested First Sprint

Start with the UI, not backend feature code.

-   [ ] **SPRINT-01** Confirm role registration policy and role
    permissions.
-   [ ] **SPRINT-02** Create UI sitemap and role navigation map.
-   [ ] **SPRINT-03** Define design tokens and shared components.
-   [ ] **SPRINT-04** Design landing, login and registration screens.
-   [ ] **SPRINT-05** Design Admin dashboard shell and overview.
-   [ ] **SPRINT-06** Design project/building and property inventory
    screens.
-   [ ] **SPRINT-07** Review the first prototype with business
    stakeholders.

**Sprint 1 exit:** Approved navigation and first clickable prototype for
authentication and Admin project/property operations.

## Backlog Notes

-   The source flowchart confirms five dashboards and the high-level
    process; it does not define every field, status, validation or
    permission.
-   Suggested statuses and detailed screen lists are planning
    elaborations.
-   Payment collection, digital signing and external government
    integrations remain out of scope until approved.
-   Do not mark a task complete until its acceptance evidence is
    available.
