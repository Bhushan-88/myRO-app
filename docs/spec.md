# MyStayRo -- Product Specification

> **Document:** `spec.md`\
> **Product:** MyStayRo -- Managed Residential Leasing Platform\
> **Business stakeholders:** MyStayRo, VTP Group, Flat Owners, Tenants
> and Society\
> **Status:** Initial product specification -- pending business
> validation\
> **Version:** 0.1

------------------------------------------------------------------------

## 1. Purpose

This document defines the initial product requirements for MyStayRo
based on the supplied end-to-end application flowchart, business model
and requirements discussions.

It is the product baseline for: 1. UI/UX design and clickable prototype.
2. Business workflow validation. 3. Backend/API and database design. 4.
Implementation and acceptance testing.

The delivery sequence is intentionally **UI first, backend second**. The
UI phase must use agreed screen flows and realistic mock data; it must
not imply that backend integrations already exist.

## 2. Product Vision

MyStayRo is a managed residential leasing platform that helps
participating VTP homeowners list and lease their flats, enables tenants
to discover properties and progress through leasing, and gives MyStayRo,
VTP and Society role-appropriate operational visibility.

The platform is more than a public property-listing site. It supports
the lifecycle from owner opt-in and property listing through tenant
enquiry, documentation, agreement coordination, handover, tenancy
support and renewal.

### 2.1 Business outcomes

-   Centralise project-wise rental inventory.
-   Make owner participation explicit and voluntary.
-   Present verified, available property listings to tenants.
-   Track enquiries and leasing progress.
-   Coordinate property/tenant documents, police-verification status,
    agreement and handover.
-   Track active tenancies, service requests and renewal milestones.
-   Provide authorised project-level operational and revenue reports.
-   Protect personal information through consent and role-based access.

### 2.2 Guiding principles

-   Owner opt-in is mandatory for managed leasing.
-   Owners may continue to use outside brokers.
-   Only eligible, verified and available listings should be published
    to tenant discovery.
-   Each role sees only authorised information and actions.
-   Business rules must be configurable where they may change, such as
    rent bands and revenue split effective dates.
-   Unconfirmed workflows must be marked as pending decisions, not
    silently assumed.

## 3. Users and Roles

The product has five primary roles.

  ------------------------------------------------------------------------
  Role                    Primary purpose         Main dashboard
                                                  capabilities
  ----------------------- ----------------------- ------------------------
  VTP / Builder           Project oversight       Projects/buildings,
                                                  inventory summary,
                                                  leasing progress,
                                                  service and revenue
                                                  reports

  MyStayRo Admin          Platform operations     Users/roles, projects,
                                                  listings, verification,
                                                  leads, documents,
                                                  tickets, renewals,
                                                  revenue and reports

  Flat Owner              Manage own property and Property details,
                          leasing                 listing status,
                                                  enquiries, shortlisted
                                                  tenant details,
                                                  documents, rent and
                                                  renewal alerts

  Tenant                  Discover and enquire    Search/browse flats,
                                                  property details,
                                                  enquiry/application,
                                                  document upload,
                                                  agreement/verification
                                                  status and service
                                                  requests

  Society                 Society-level oversight Inventory/leasing
                                                  status, tenancy/process
                                                  status, revenue share
                                                  and resident service
                                                  experience
  ------------------------------------------------------------------------

### 3.1 Role and account policy

The reference flowchart shows role selection in registration and five
dashboards after login. The following must be confirmed: - Whether all
five roles can self-register. - Whether VTP, Society and MyStayRo Admin
accounts are invitation-only or administrator-created. - Whether a user
can hold more than one role. - Whether a user can be associated with
more than one project.

Until confirmed, the UI prototype should support the role-selection
journey as a configurable flow and clearly mark restricted roles as
pending policy.

## 4. Scope

### 4.1 In scope

1.  Registration, email/mobile OTP verification and account activation.
2.  Email/password login, login failure and password reset.
3.  Role-based dashboards and permissions.
4.  Project, building and property management.
5.  Owner opt-in, consent record and withdrawal request.
6.  Property profile, photos, documents, furnishing, availability and
    rent band.
7.  Property verification and listing publication.
8.  Tenant search, property details and enquiry/application.
9.  Lead and enquiry management.
10. Tenant/property document tracking.
11. Police-verification workflow status tracking.
12. Agreement coordination and status tracking.
13. Handover and tenancy activation.
14. Active tenancy and expiry tracking.
15. Service request/ticket management.
16. 90-, 60- and 30-day renewal reminders.
17. Facilitation-fee revenue split and reporting.
18. Business dashboards, reports, audit and privacy controls.

### 4.2 Not confirmed / excluded until approved

-   Online rent or security-deposit collection.
-   Payment gateway, bank settlement, refund or reconciliation
    integration.
-   Invoice and tax automation.
-   Digital signature/e-signature.
-   Direct integration with police/government systems.
-   Automated tenant background scoring.
-   External broker portal or broker commission.
-   Native mobile applications.
-   Maintenance billing or full society accounting.

## 5. End-to-End Business Workflows

### 5.1 Account registration and authentication

**Existing user** 1. Open MyStayRo. 2. Choose existing-member/login
path. 3. Enter email and password. 4. Validate credentials. 5. On
success, resolve assigned role and open its dashboard. 6. On failure,
show a safe error and allow retry or password recovery.

**New user** 1. Open registration. 2. Complete registration form and
select role. 3. Verify email or mobile using OTP. 4. Create password. 5.
Activate account. 6. Authenticate and open the authorised dashboard.

**Password reset** 1. Select Forgot Password. 2. Submit registered
email/mobile identifier. 3. Complete approved OTP/token verification. 4.
Set a new password. 5. Return to login.

Security requirements: - Passwords are never stored in plaintext. -
OTP/reset tokens expire and are single-use. - Apply rate limits to login
and OTP/reset attempts. - Avoid account enumeration in reset
responses. - Enforce authorisation server-side, not only by hiding UI
controls.

### 5.2 Owner onboarding and consent

1.  VTP introduces MyStayRo around the possession journey.
2.  Owner reviews the optional service.
3.  Owner chooses to participate or decline.
4.  If declined, no managed listing is created; outside-broker choice
    remains unaffected.
5.  If accepted, owner registers and records consent.
6.  Owner creates/completes property profile.
7.  MyStayRo reviews the property information and listing.

Consent record should include status, date/time, purpose and
consent-text/version. Withdrawal should be supported subject to approved
legal retention rules.

### 5.3 Property setup and verification

1.  Associate property with project, building/wing and owner.
2.  Capture unit type, size, furnishing and features.
3.  Upload photos and required property documents.
4.  Capture availability and proposed rent.
5.  Apply the approved project rent-band configuration.
6.  Submit for review.
7.  Admin verifies, rejects with remarks or requests corrections.
8.  Publish only eligible verified/available listings.

Proposed listing states (confirm before implementation): Draft, Pending
Verification, Changes Required, Verified, Available, Enquiry Received,
In Leasing Process, Occupied/Tenanted, Unavailable, Withdrawn.

### 5.4 Tenant discovery and enquiry

1.  Tenant browses available listings.
2.  Tenant filters/compares project, size, rent and furnishing.
3.  Tenant opens property details.
4.  Tenant submits enquiry/application.
5.  MyStayRo Admin receives and manages the lead.
6.  Follow-up and leasing progress are recorded.
7.  Enquiry is closed with an outcome.

Proposed enquiry states (confirm before implementation): New, Contact
Pending, Contacted, Interested, Documentation Pending, Agreement in
Progress, Closed -- Successful, Closed -- Unsuccessful, Cancelled.

### 5.5 Leasing operations

1.  Collect required tenant information/documents.
2.  Track document review and missing items.
3.  Track police-verification requirement and status.
4.  Coordinate rental agreement preparation and status.
5.  Track handover completion.
6.  Activate tenancy with agreed start/end dates.

The source confirms workflow tracking/coordination, not direct
police-system integration or e-signature.

### 5.6 Active tenancy, service and renewal

-   Link tenancy to property, owner and tenant.
-   Track start date, end date and status.
-   Allow authorised owner/tenant users to raise service requests.
-   Admin reviews, assigns and tracks tickets to closure.
-   Generate renewal milestones 90, 60 and 30 days before expiry.
-   Record renewal or non-renewal.
-   If renewed, update tenancy dates/documents.
-   If not renewed, close tenancy and update property availability
    according to approved rules.

Notification channels and recipients require confirmation.

### 5.7 Commercial revenue workflow

The business model describes a one-time tenant facilitation/consultation
fee equal to one month's rent.

  Beneficiary     Before Society formation   After Society formation
  ------------- -------------------------- -------------------------
  MyStayRo                             60%                       60%
  VTP Group                            40%                       20%
  Society                               0%                       20%
  **Total**                       **100%**                  **100%**

For a ₹25,000 fee: - Before formation: MyStayRo ₹15,000; VTP ₹10,000;
Society ₹0. - After formation: MyStayRo ₹15,000; VTP ₹5,000; Society
₹5,000.

The application must retain the applicable project Society-formation
status/effective date, fee basis, calculated allocations and audit
trail. Fee collection, tax, invoices, refunds, settlement and
reconciliation are pending business decisions.

## 6. Functional Requirements

Requirement IDs are stable references for design, development and
testing.

### 6.1 Authentication and user management

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  AUTH-001                User can open login and Must
                          registration journeys.  

  AUTH-002                Registration captures   Must
                          required profile fields 
                          and role selection      
                          according to account    
                          policy.                 

  AUTH-003                User verifies email or  Must
                          mobile through OTP      
                          before activation.      

  AUTH-004                User can create a       Must
                          password and activate   
                          the account.            

  AUTH-005                Existing user can log   Must
                          in using email and      
                          password.               

  AUTH-006                Invalid login displays  Must
                          a safe error and        
                          supports retry.         

  AUTH-007                User can request        Must
                          password reset using    
                          the approved            
                          verification flow.      

  AUTH-008                Authenticated user is   Must
                          routed to the correct   
                          role dashboard.         

  AUTH-009                Protected APIs enforce  Must
                          role and record-level   
                          permissions.            

  AUTH-010                Important               Should
                          account/security events 
                          are logged.             
  -----------------------------------------------------------------------

### 6.2 Project and property management

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  PROP-001                Admin can create and    Must
                          maintain projects.      

  PROP-002                Admin can maintain      Must
                          buildings/wings under   
                          projects.               

  PROP-003                Property is associated  Must
                          with project, building  
                          and owner.              

  PROP-004                Property profile        Must
                          captures approved       
                          specifications and      
                          furnishing.             

  PROP-005                Property supports       Must
                          photographs and secure  
                          document references.    

  PROP-006                Property captures       Must
                          availability and        
                          proposed rent.          

  PROP-007                Authorised users can    Must
                          configure project rent  
                          bands.                  

  PROP-008                Admin can review/verify Must
                          or reject property      
                          listings with remarks.  

  PROP-009                Tenant discovery        Must
                          displays only eligible  
                          verified/available      
                          listings.               

  PROP-010                Important property      Should
                          status changes are      
                          auditable.              
  -----------------------------------------------------------------------

### 6.3 Owner and consent

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  OWN-001                 Owner can               Must
                          register/complete their 
                          profile.                

  OWN-002                 Managed listing         Must
                          requires recorded owner 
                          consent.                

  OWN-003                 Consent stores          Must
                          timestamp, purpose and  
                          text/version.           

  OWN-004                 Owner can view and      Must
                          update permitted        
                          property details.       

  OWN-005                 Owner can request       Must
                          withdrawal from managed 
                          service.                

  OWN-006                 Withdrawal follows      Must
                          approved retention and  
                          closure rules.          
  -----------------------------------------------------------------------

### 6.4 Tenant and enquiry

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  TEN-001                 Tenant can browse       Must
                          available property      
                          inventory.              

  TEN-002                 Tenant can              Should
                          search/filter using     
                          approved criteria.      

  TEN-003                 Tenant can view         Must
                          property details and    
                          photos.                 

  TEN-004                 Tenant can submit an    Must
                          enquiry/application for 
                          a property.             

  TEN-005                 Admin can view, assign  Must
                          and update enquiries.   

  TEN-006                 Enquiry history and     Should
                          closure outcome are     
                          retained.               
  -----------------------------------------------------------------------

### 6.5 Leasing and document workflows

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  LEASE-001               Authorised users can    Must
                          upload and track        
                          required documents.     

  LEASE-002               Documents are linked to Must
                          the correct business    
                          record.                 

  LEASE-003               Admin can record        Must
                          document review status  
                          and remarks.            

  LEASE-004               Police-verification     Must
                          requirement/status can  
                          be tracked.             

  LEASE-005               Agreement status and    Must
                          secure document         
                          reference can be        
                          tracked.                

  LEASE-006               Handover progress and   Must
                          completion can be       
                          recorded.               

  LEASE-007               Tenancy can be          Must
                          activated with approved 
                          dates.                  
  -----------------------------------------------------------------------

### 6.6 Tenancy, service and renewal

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  RENT-001                Application maintains   Must
                          current and historical  
                          tenancy records.        

  RENT-002                Authorised owner/tenant Must
                          can raise service       
                          requests.               

  RENT-003                Admin can assign,       Must
                          update and close        
                          service tickets.        

  RENT-004                Application identifies  Must
                          upcoming tenancy        
                          expiry.                 

  RENT-005                90-, 60- and 30-day     Must
                          renewal milestones are  
                          generated.              

  RENT-006                Renewal/non-renewal     Must
                          outcome can be          
                          recorded.               

  RENT-007                Renewal updates         Must
                          relevant tenancy        
                          dates/documents.        
  -----------------------------------------------------------------------

### 6.7 Revenue and reporting

  -----------------------------------------------------------------------
  ID                      Requirement             Priority
  ----------------------- ----------------------- -----------------------
  REV-001                 Project records Society Must
                          formation status and    
                          approved effective      
                          date.                   

  REV-002                 Application calculates  Must
                          the applicable 60/40 or 
                          60/20/20 allocation.    

  REV-003                 Allocation records      Must
                          retain fee basis and    
                          calculation details.    

  REV-004                 Authorised roles can    Must
                          view permitted revenue  
                          reports.                

  RPT-001                 VTP can view project    Must
                          inventory and leasing   
                          summaries.              

  RPT-002                 Admin can view          Must
                          operational workflow    
                          reports.                

  RPT-003                 Society can view        Must
                          approved inventory,     
                          leasing and revenue     
                          information.            

  RPT-004                 Business can review     Should
                          opt-in, inventory,      
                          enquiry, turnaround,    
                          renewal, satisfaction   
                          and revenue metrics.    
  -----------------------------------------------------------------------

## 7. Dashboard Screen Inventory -- UI Design Scope

The UI design phase should create desktop-first responsive screens.
Mobile layouts should be considered for tenant and owner journeys. Exact
breakpoints and device support will be agreed during design.

### 7.1 Shared screens

-   Landing / service introduction.
-   Login.
-   Registration and role selection.
-   OTP verification.
-   Create password / account activation.
-   Forgot password / reset password.
-   Access denied / session expired.
-   Profile and account settings.
-   Notification centre (if approved).
-   Help/support entry point.

### 7.2 VTP / Builder screens

-   Overview dashboard.
-   Project/building list and detail.
-   Inventory summary.
-   Leasing progress.
-   Service summary.
-   Revenue reports.

### 7.3 MyStayRo Admin screens

-   Admin overview dashboard.
-   Project management.
-   Building/wing management.
-   User and role management.
-   Owner/consent management.
-   Property inventory list and detail.
-   Listing verification queue and review detail.
-   Rent-band configuration.
-   Tenant/enquiry lead list and detail.
-   Document review workspace.
-   Police-verification status.
-   Agreement and handover tracking.
-   Tenancy list and detail.
-   Service-ticket queue and detail.
-   Renewal calendar/queue.
-   Revenue configuration and allocation reports.
-   Audit/activity view.

### 7.4 Flat Owner screens

-   Owner dashboard.
-   My properties list.
-   Property detail/edit.
-   Create property listing.
-   Upload photos/documents.
-   Listing status and verification feedback.
-   Enquiries and shortlisted tenant details.
-   Tenancy/agreement detail.
-   Renewal alerts.
-   Service requests.
-   Consent and withdrawal.

### 7.5 Tenant screens

-   Property discovery/search.
-   Search results and filters.
-   Property detail.
-   Enquiry/application form.
-   My enquiries/applications.
-   Document upload and status.
-   Agreement/verification progress.
-   Active tenancy.
-   Service request creation and tracking.

### 7.6 Society screens

-   Society overview.
-   Project inventory and leasing status.
-   Tenancy/process status.
-   Revenue share summary.
-   Service request/resident experience summary.
-   Reports.

### 7.7 UI design deliverables

For each screen, produce: - Screen purpose and intended role. - Entry
point and exit/navigation. - Main components and data fields. - Primary
and secondary actions. - Empty, loading, error and success states. -
Validation rules and messages. - Permission-dependent visibility. -
Responsive behaviour. - Links to requirement IDs. - Clickable prototype
for key journeys.

## 8. UX and Interaction Rules

-   Use a consistent application shell: role-aware navigation, page
    title, breadcrumbs where useful, profile menu and notifications if
    approved.
-   Keep common actions visually consistent across dashboards.
-   Use tables for operational queues with search, filters, sorting and
    pagination where appropriate.
-   Use clear status labels and avoid relying on colour alone.
-   Confirm destructive or irreversible actions.
-   Show meaningful empty states with next steps.
-   Preserve form values after recoverable validation errors.
-   Provide upload progress, file constraints and clear document status.
-   Ensure keyboard navigation, readable contrast and accessible labels.
-   Design loading, error, no-permission and session-expiry states.
-   Do not show confidential tenant/owner details to roles that do not
    need them.

## 9. Data Model -- Initial Logical Entities

This is a conceptual inventory for later database design, not a final
schema.

  -----------------------------------------------------------------------
  Entity                              Purpose
  ----------------------------------- -----------------------------------
  Users                               Account and authentication identity

  Roles                               Supported roles

  UserRoles                           User-to-role association

  Projects                            VTP project information

  Buildings                           Building/wing information

  Properties                          Flat/property records

  Owners                              Owner profile

  OwnerConsents                       Consent and withdrawal history

  PropertyImages                      Property photographs

  PropertyDocuments                   Property documents

  RentBands                           Project-wise rental configuration

  Tenants                             Tenant profile

  Enquiries                           Tenant enquiries and lead status

  Tenancies                           Current and historical tenancies

  TenantDocuments                     Tenant documents

  Agreements                          Agreement details and file
                                      references

  PoliceVerifications                 Verification workflow tracking

  HandoverRecords                     Handover tracking

  ServiceTickets                      Service requests

  RenewalReminders                    90/60/30-day reminders

  SocietySettings                     Society formation and revenue
                                      configuration

  FeeTransactions                     Facilitation-fee record, if fee
                                      processing is in scope

  RevenueAllocations                  Beneficiary calculation and
                                      allocation

  AuditLogs                           Important user and data-access
                                      activities
  -----------------------------------------------------------------------

Key relationships: - Project has many buildings; building has many
properties. - Property has an owner association according to the
approved ownership model. - Property can have multiple enquiries over
time. - Property can have multiple tenancy records over its lifetime. -
Tenancy links property, owner and tenant. - Documents link to the
relevant business record and have protected access. - Revenue allocation
links to fee/transaction, project and applicable split.

## 10. Non-Functional Requirements

  -----------------------------------------------------------------------
  Area                                Requirement
  ----------------------------------- -----------------------------------
  Security                            Server-side authentication and
                                      authorisation; secure password
                                      hashing; protected file access

  Privacy                             Consent, data minimisation, purpose
                                      limitation and approved retention

  Auditability                        Important account, consent,
                                      listing, document, tenancy and
                                      revenue changes are traceable

  Performance                         Common dashboard/listing screens
                                      should load within agreed targets
                                      under expected pilot load

  Reliability                         Define backup, restore and recovery
                                      expectations before production

  Usability                           Clear role-specific journeys and
                                      actionable error/empty states

  Accessibility                       Keyboard support, accessible
                                      labels, contrast and status not
                                      conveyed by colour alone

  Maintainability                     Modular business domains,
                                      documented APIs and automated tests

  Scalability                         Project and property volumes can
                                      grow without redesigning core
                                      relationships

  Compatibility                       Supported browser/device matrix to
                                      be agreed during UI design
  -----------------------------------------------------------------------

Specific numeric service-level targets are pending non-functional
requirements review.

## 11. Acceptance Criteria -- Product Level

-   All approved roles can authenticate and reach the correct dashboard.
-   Protected actions and records are enforced by server-side
    permissions.
-   Owner consent is required before managed listing.
-   Admin can manage projects, buildings, properties and verification.
-   Tenant can discover eligible inventory and submit an enquiry.
-   Admin can manage the enquiry and leasing progress.
-   Required document, verification, agreement and handover statuses can
    be tracked.
-   Tenancy and service requests can be managed.
-   90/60/30-day renewal milestones can be generated without duplicate
    reminders.
-   Revenue allocation follows approved Society formation rules.
-   VTP and Society see only their approved information.
-   Security, privacy and audit tests pass.
-   Business stakeholders approve the UAT results.

## 12. Open Business Decisions

These items must be resolved before the relevant implementation is
finalised.

1.  Which roles can self-register? Which require invitation or approval?
2.  Can a user hold multiple roles or belong to multiple projects?
3.  Is email OTP, mobile OTP or either required?
4.  Can properties have joint owners or multiple owner accounts?
5.  Who verifies ownership and approves property listings?
6.  Who sets/approves final rent? Can rent be negotiated?
7.  Does the owner approve or reject a proposed tenant?
8.  Can a tenant enquire about multiple properties?
9.  What tenant fields and documents are mandatory?
10. Who performs police verification? Is there any external integration?
11. Who prepares, uploads and signs agreements?
12. Who initiates renewal and receives each reminder?
13. What are service categories, priorities and escalation rules?
14. How is the one-month facilitation fee calculated?
15. What event/date activates the Society revenue split?
16. Who collects the fee and settles beneficiaries?
17. Are tax, invoice, refund and reconciliation functions required?
18. What are approved notification channels?
19. What are privacy wording and document-retention periods?
20. What are pilot volumes, performance targets and UAT sign-off
    criteria?

## 13. Product Boundaries and Assumptions

-   This specification is based on the supplied flowchart and business
    model discussions.
-   Five roles, authentication journey, role-specific dashboard
    functions, owner consent, property listing, tenant enquiry, leasing
    coordination, tenancy support, renewal milestones and revenue split
    are source-derived.
-   Proposed statuses, screen lists, data entities, UX rules, security
    elaborations and acceptance criteria are planning elaborations.
-   Unconfirmed external integrations and payment functions are not
    treated as committed scope.
-   The business must approve open decisions before this specification
    is baselined as final.
