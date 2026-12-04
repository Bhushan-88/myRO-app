# MyStayRo -- Implementation Plan

> **Document:** `plan.md`\
> **Strategy:** UI/UX first, backend/API second, integration and UAT
> after\
> **Status:** Initial plan -- sequence and estimates to be validated

------------------------------------------------------------------------

## 1. Objective

Deliver MyStayRo in controlled stages, beginning with business workflow
validation and UI/UX design, followed by backend architecture,
database/API implementation, integration, testing and pilot readiness.

The key principle is to **design and validate the user experience before
committing to backend contracts**. The UI prototype should use mock data
and clearly labelled simulated actions until APIs are available.

## 2. Recommended Solution Direction

The following is a proposed stack, consistent with the current project
discussion. Confirm versions and hosting choices before implementation.

  -----------------------------------------------------------------------
  Layer                   Proposed technology     Responsibility
  ----------------------- ----------------------- -----------------------
  Frontend                Angular                 Responsive web
                                                  application and five
                                                  role-based dashboards

  Backend                 ASP.NET Core Web API on Business logic, APIs
                          .NET 10                 and authorisation

  Data access             Entity Framework Core   Database mapping and
                                                  migrations

  Database                SQL Server              Transactional
                                                  application data

  Authentication          JWT-based               Sign-in and API
                          authentication with     identity
                          secure token/session    
                          handling                

  File storage            Azure Blob Storage      Property photos and
                                                  private documents

  Hosting                 Azure                   Application hosting,
                                                  secrets, monitoring and
                                                  deployment

  API documentation       OpenAPI / Swagger       API contracts and
                                                  developer collaboration
  -----------------------------------------------------------------------

This is a recommendation, not a source-derived business requirement. The
final hosting, identity provider, storage and notification services need
approval.

## 3. Delivery Principles

1.  Treat `spec.md` as the functional baseline.
2.  Resolve business decisions before implementing affected rules.
3.  Start with user journeys and low/high-fidelity UI design.
4.  Validate role navigation and screen permissions with stakeholders.
5.  Build a clickable prototype using mock data.
6.  Define API contracts from approved screens and workflows.
7.  Implement backend modules in dependency order.
8.  Integrate frontend and backend incrementally.
9.  Test role access, privacy, business calculations and lifecycle
    transitions.
10. Pilot with a limited project and measure agreed outcomes.

## 4. Phase 0 -- Requirement Validation and Project Setup

### Goals

-   Confirm the business workflow and scope.
-   Identify decision owners.
-   Establish the project structure and delivery process.

### Activities

-   Review `spec.md`, `task.md` and source flowchart with stakeholders.
-   Confirm registration policy and role provisioning.
-   Confirm owner consent and withdrawal rules.
-   Confirm listing verification and rent approval process.
-   Confirm tenant enquiry and owner approval process.
-   Confirm documents, police verification, agreement and handover
    responsibilities.
-   Confirm renewal notification recipients/channels.
-   Confirm fee calculation and Society formation effective date.
-   Confirm privacy, retention and audit expectations.
-   Agree pilot project, volumes, success measures and UAT owners.

### Deliverables

-   Approved scope and decision log.
-   Updated specification.
-   Prioritised MVP backlog.
-   Initial acceptance-test scenarios.

### Exit criteria

No unresolved decision blocks the first UI design iteration.

## 5. Phase 1 -- UI/UX Design (First Major Delivery)

**This is the first implementation-facing phase. Do not start with
backend CRUD APIs before validating the main journeys and screens.**

### 5.1 Design foundation

-   Define design system: colour, typography, spacing, grid, buttons,
    inputs, tables, cards, status chips and modals.
-   Define responsive behaviour and supported browser sizes.
-   Define application shell and role-aware navigation.
-   Define accessibility and form-validation patterns.
-   Define common loading, empty, error, success and no-access states.

### 5.2 Shared authentication screens

Design: - Landing/service introduction. - Login. - Registration and role
selection. - Email/mobile OTP verification. - Create password and
activate account. - Forgot password. - Reset password. - Session
expired/access denied. - Profile/account settings.

### 5.3 MyStayRo Admin screens

Prioritise the operational backbone: - Admin dashboard. - Projects and
buildings. - User and role management. - Owner consent and onboarding
queue. - Property inventory. - Listing verification/review. - Rent-band
configuration. - Tenant enquiries/leads. - Document review. -
Police-verification status. - Agreement and handover tracking. - Tenancy
list/detail. - Service-ticket queue/detail. - Renewal queue/calendar. -
Revenue configuration and reports.

### 5.4 Flat Owner screens

-   Owner dashboard.
-   My properties.
-   Property create/edit.
-   Photos and document upload.
-   Listing verification status and remarks.
-   Enquiries/shortlisted tenants.
-   Tenancy/agreement details.
-   Renewal alerts.
-   Service requests.
-   Consent/withdrawal.

### 5.5 Tenant screens

-   Property discovery.
-   Search and filters.
-   Property details.
-   Enquiry/application form.
-   My enquiries.
-   Document upload/status.
-   Agreement/verification progress.
-   Active tenancy.
-   Service request creation/tracking.

### 5.6 VTP / Builder screens

-   Overview.
-   Project/building information.
-   Inventory summary.
-   Leasing progress.
-   Service summary.
-   Revenue reports.

### 5.7 Society screens

-   Society overview.
-   Inventory and leasing status.
-   Tenancy/process status.
-   Revenue-share summary.
-   Service/resident-experience summary.
-   Reports.

### 5.8 Prototype and validation

Build a clickable prototype for these end-to-end journeys:

1.  New owner registration → consent → property profile.
2.  Admin review → verify listing → publish.
3.  Tenant browse → property detail → enquiry.
4.  Admin enquiry handling → documents → verification → agreement →
    handover.
5.  Tenancy activation → service request → renewal reminder.
6.  Admin revenue report → VTP/Society role-specific views.
7.  Existing user login → role dashboard → logout.

Use realistic but fictional data. Clearly identify mock data and
simulated actions.

### UI phase deliverables

-   Approved design system.
-   Screen inventory and navigation map.
-   Wireframes and high-fidelity screens.
-   Clickable prototype.
-   Field-level validation notes.
-   Role/permission visibility matrix.
-   UI-to-requirement traceability.
-   Updated open-decision log.

### UI phase exit criteria

-   Stakeholders approve the main journeys.
-   Each role's dashboard and navigation are reviewed.
-   Important empty/error/loading states are designed.
-   Required fields and actions are understood.
-   API design can be derived from approved screens and workflows.

## 6. Phase 2 -- Backend Architecture and Foundation

Begin after the core UI journeys and business rules are approved.

### 6.1 Architecture decisions

-   Choose modular monolith as the initial architecture unless
    scale/team needs justify distributed services.
-   Define solution/project structure.
-   Define API versioning and response/error conventions.
-   Define authentication, authorisation and role/record-level policies.
-   Define database naming, keys, indexes and migration policy.
-   Define private file-storage access strategy.
-   Define logging, audit and exception handling.
-   Define configuration and secret management.
-   Define automated build/test pipeline.

### 6.2 Suggested backend modules

1.  Identity and Access
2.  User/Profile Management
3.  Project and Building Management
4.  Owner and Consent Management
5.  Property and Inventory Management
6.  Rent Band Management
7.  Tenant and Enquiry Management
8.  Document Management
9.  Leasing Workflow
10. Tenancy Management
11. Service Desk
12. Renewal Management
13. Revenue Management
14. Reporting and Audit

### 6.3 Foundation deliverables

-   Backend solution and project structure.
-   Environment configuration.
-   Database connection and first migrations.
-   Authentication and authorisation foundation.
-   API conventions and OpenAPI setup.
-   Logging and exception handling.
-   Unit/integration test foundation.
-   CI pipeline.

## 7. Phase 3 -- Backend Module Implementation

Implement in dependency order.

  ---------------------------------------------------------------------------------------
                         Order Module                Key outcomes
  ---------------------------- --------------------- ------------------------------------
                             1 Identity and access   Registration, OTP adapter,
                                                     activation, login, reset, roles and
                                                     policies

                             2 User/profile          User profile, role association and
                                                     account status

                             3 Project/building      Project and building hierarchy

                             4 Owner/consent         Owner profile, consent history and
                                                     withdrawal

                             5 Property/inventory    Property CRUD, photos/doc
                                                     references, availability and listing
                                                     status

                             6 Rent bands            Project/unit/size/furnishing-based
                                                     configuration

                             7 Verification          Listing review, approval, rejection
                                                     and remarks

                             8 Tenant/enquiry        Tenant profile, search query support
                                                     and enquiry lifecycle

                             9 Documents             Secure metadata, upload/download
                                                     authorisation and review status

                            10 Leasing workflow      Police verification status,
                                                     agreement and handover tracking

                            11 Tenancy               Tenancy activation, dates, history
                                                     and status

                            12 Service desk          Ticket create, assign, update and
                                                     close

                            13 Renewal               90/60/30-day milestone generation
                                                     and renewal outcome

                            14 Revenue               Fee basis, Society formation status
                                                     and allocation calculation

                            15 Reporting/audit       Role-specific summaries, operational
                                                     reports and audit views
  ---------------------------------------------------------------------------------------

External services such as email/SMS/WhatsApp, payment and government
verification should be integrated only after provider, business process,
security and budget approvals.

## 8. Phase 4 -- Frontend/Backend Integration

Integrate by complete user journey, not by connecting every screen at
once.

Recommended order: 1. Login and role dashboard routing. 2. Admin
project/building setup. 3. Owner consent and property creation. 4. Admin
listing verification. 5. Tenant discovery and enquiry. 6. Admin lead and
document workflow. 7. Agreement/handover and tenancy activation. 8.
Service tickets and renewal reminders. 9. Revenue reporting and
VTP/Society dashboards.

For every integration: - Confirm request/response contract. - Confirm
validation and error behaviour. - Confirm permission rules. - Confirm
loading/empty/error states. - Add automated API and UI tests. - Verify
audit records.

## 9. Phase 5 -- Testing and Quality

### Functional testing

-   Registration and OTP.
-   Login, reset and role routing.
-   Owner consent and withdrawal.
-   Property creation, verification and publication.
-   Tenant search and enquiry.
-   Document upload and permissions.
-   Leasing status tracking.
-   Tenancy activation.
-   Service-ticket lifecycle.
-   Renewal reminders.
-   Revenue calculations and reports.

### Security/privacy testing

-   Unauthorised API access.
-   Cross-owner and cross-tenant data access.
-   Role escalation attempts.
-   Private document URL/access checks.
-   OTP/reset abuse and rate limiting.
-   Consent and withdrawal audit.
-   Sensitive data in logs.

### Business testing

-   Before/after Society formation revenue scenarios.
-   Property lifecycle and tenancy lifecycle.
-   Duplicate reminder prevention.
-   Rejected/missing document scenarios.
-   Owner declines participation.
-   Listing becomes unavailable or withdrawn.
-   Enquiry unsuccessful/cancelled.
-   Tenancy not renewed.

### UAT

Business users from each role validate their approved journeys and sign
off against acceptance criteria.

## 10. Phase 6 -- Pilot and Release

-   Configure pilot project and users.
-   Load approved project/building/property data.
-   Train MyStayRo Admin users.
-   Validate owner onboarding and consent.
-   Monitor listing verification and enquiry handling.
-   Monitor documentation and tenancy workflows.
-   Review support tickets and renewal scheduling.
-   Review agreed KPIs.
-   Capture issues and prioritise fixes.
-   Obtain business go/no-go approval.

The business proposal mentions a 90-day pilot. Calendar dates, pilot
size, targets and exit thresholds are still to be agreed.

## 11. Suggested Repository Structure

A possible repository structure, subject to team preference:

``` text
MyStayRo/
├── docs/
│   ├── spec.md
│   ├── plan.md
│   ├── task.md
│   ├── decisions/
│   ├── workflows/
│   └── api/
├── frontend/
│   └── mystayro-web/
├── backend/
│   └── MyStayRo.sln
├── tests/
│   ├── frontend/
│   ├── backend-unit/
│   └── backend-integration/
└── README.md
```

## 12. Definition of Ready

A feature is ready for development when: - Its business purpose and
actor are known. - The relevant workflow is approved. - UI screen and
states are designed. - Required fields and validation are documented. -
Permissions are defined. - Acceptance criteria are testable. -
Dependencies and open decisions are resolved or explicitly deferred.

## 13. Definition of Done

A feature is complete when: - UI matches the approved design. - API and
persistence behaviour meet the specification. - Server-side
authorisation is enforced. - Validation and error states are
implemented. - Audit/privacy requirements are met. - Automated tests
pass. - UI/API integration is verified. - Relevant documentation is
updated. - Business acceptance is recorded where required.

## 14. Key Risks and Mitigations

  -----------------------------------------------------------------------
  Risk                                Mitigation
  ----------------------------------- -----------------------------------
  Unclear role provisioning           Confirm
                                      self-registration/invitation policy
                                      before finalising auth screens

  Owner consent ambiguity             Approve consent wording, history
                                      and withdrawal workflow

  Property approval ambiguity         Define verification responsibility
                                      and status transitions

  Unclear tenant selection process    Confirm owner approval and lead
                                      closure rules

  External verification dependency    Begin with manual status tracking;
                                      integrate only after approval

  Payment scope uncertainty           Keep fee calculation/reporting
                                      distinct from payment collection

  Personal data exposure              Define role/record-level
                                      permissions and test cross-account
                                      access

  Reminder delivery uncertainty       Design reminder records first;
                                      integrate channels after approval

  Revenue split effective date        Define Society formation event/date
                                      and historical calculation rules
  -----------------------------------------------------------------------

## 15. Recommended Immediate Next Step

Start Phase 1 with a UI sitemap and navigation model, then design the
shared authentication flow and Admin dashboard first. Admin workflows
establish the operational data and statuses used by Owner, Tenant, VTP
and Society screens.

Do not start backend implementation until the key workflows, screen
fields, role permissions and business decisions needed for the first
release are approved.
