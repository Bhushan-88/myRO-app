import { Routes } from '@angular/router';
import { UserRole } from '../../core/models/user-role';
import { ProjectsListComponent } from './projects-list/projects-list.component';
import { VerificationQueueComponent } from './verification-queue/verification-queue.component';
import { VerificationDetailComponent } from './verification-detail/verification-detail.component';
import { OverviewComponent } from './overview/overview.component';
import { PropertiesListComponent } from './properties-list/properties-list.component';
import { EnquiriesListComponent } from './enquiries-list/enquiries-list.component';
import { RevenueComponent } from './revenue/revenue.component';
import { ConsentComponent } from './consent/consent.component';
import { TenantDiscoverComponent } from './tenant-discover/tenant-discover.component';
import { TenantPropertyDetailComponent } from './tenant-property-detail/tenant-property-detail.component';
import { AdminDocumentsComponent } from './admin-documents/admin-documents.component';
import { TenantDocumentsComponent } from './tenant-documents/tenant-documents.component';
import { OwnerDocumentsComponent } from './owner-documents/owner-documents.component';
import { AdminPoliceVerificationComponent } from './admin-police-verification/admin-police-verification.component';
import { TenanciesListComponent } from './tenancies-list/tenancies-list.component';
import { ProfileComponent } from './profile/profile.component';
import { AccessDeniedComponent } from './access-denied/access-denied.component';
import { AdminUsersComponent } from './admin-users/admin-users.component';
import { AdminConsentQueueComponent } from './admin-consent-queue/admin-consent-queue.component';
import { OwnerListingFormComponent } from './owner-listing-form/owner-listing-form.component';
import { AdminRentBandsComponent } from './admin-rent-bands/admin-rent-bands.component';
import { EnquiryDetailComponent } from './enquiry-detail/enquiry-detail.component';
import { AdminProjectDetailComponent } from './admin-project-detail/admin-project-detail.component';
import { ServiceTicketsComponent } from './service-tickets/service-tickets.component';
import { RenewalsComponent } from './renewals/renewals.component';
import { OperationalReportsComponent } from './operational-reports/operational-reports.component';
import { AdminAuditComponent } from './admin-audit/admin-audit.component';
import { TenantLeasingProgressComponent } from './tenant-leasing-progress/tenant-leasing-progress.component';

const sharedTail: Routes = [
  { path: 'profile', component: ProfileComponent },
  { path: 'access-denied', component: AccessDeniedComponent },
];

export function portalRoutesForRole(role: UserRole): Routes {
  const adminChildren: Routes = [
    { path: '', component: OverviewComponent },
    { path: 'users', component: AdminUsersComponent },
    { path: 'consent', component: AdminConsentQueueComponent },
    { path: 'projects/new', component: AdminProjectDetailComponent },
    { path: 'projects/:id', component: AdminProjectDetailComponent },
    { path: 'projects', component: ProjectsListComponent },
    { path: 'properties', component: PropertiesListComponent },
    { path: 'verification/:id', component: VerificationDetailComponent },
    { path: 'verification', component: VerificationQueueComponent },
    { path: 'rent-bands', component: AdminRentBandsComponent },
    { path: 'enquiries', component: EnquiriesListComponent },
    { path: 'enquiries/detail/:id', component: EnquiryDetailComponent },
    { path: 'documents', component: AdminDocumentsComponent },
    { path: 'police-verification', component: AdminPoliceVerificationComponent },
    { path: 'leasing', component: EnquiriesListComponent },
    { path: 'tenancies', component: TenanciesListComponent },
    { path: 'tickets', component: ServiceTicketsComponent },
    { path: 'renewals', component: RenewalsComponent },
    { path: 'revenue', component: RevenueComponent },
    { path: 'reports', component: OperationalReportsComponent },
    { path: 'audit', component: AdminAuditComponent },
    ...sharedTail,
  ];

  const ownerChildren: Routes = [
    { path: '', component: OverviewComponent },
    { path: 'properties', component: PropertiesListComponent },
    { path: 'listing/new', component: OwnerListingFormComponent },
    { path: 'listing/edit/:id', component: OwnerListingFormComponent },
    { path: 'uploads', component: OwnerDocumentsComponent },
    { path: 'enquiries', component: EnquiriesListComponent },
    { path: 'enquiries/detail/:id', component: EnquiryDetailComponent },
    { path: 'consent', component: ConsentComponent },
    { path: 'tenancy', component: TenanciesListComponent },
    { path: 'renewals', component: RenewalsComponent },
    { path: 'services', component: ServiceTicketsComponent },
    ...sharedTail,
  ];

  const tenantChildren: Routes = [
    { path: '', pathMatch: 'full', redirectTo: 'discover' },
    { path: 'discover', component: TenantDiscoverComponent },
    { path: 'property/:id', component: TenantPropertyDetailComponent },
    { path: 'enquiry/:id', redirectTo: 'property/:id', pathMatch: 'full' },
    { path: 'enquiries', component: EnquiriesListComponent },
    { path: 'enquiries/detail/:id', component: EnquiryDetailComponent },
    { path: 'documents', component: TenantDocumentsComponent },
    { path: 'leasing-progress', component: TenantLeasingProgressComponent },
    { path: 'tenancy', component: TenanciesListComponent },
    { path: 'services', component: ServiceTicketsComponent },
    { path: 'renewals', component: RenewalsComponent },
    ...sharedTail,
  ];

  const vtpChildren: Routes = [
    { path: '', component: OverviewComponent },
    { path: 'projects', component: ProjectsListComponent },
    { path: 'inventory', component: PropertiesListComponent },
    { path: 'leasing', component: EnquiriesListComponent },
    { path: 'services', component: OperationalReportsComponent },
    { path: 'revenue', component: RevenueComponent },
    ...sharedTail,
  ];

  const societyChildren: Routes = [
    { path: '', component: OverviewComponent },
    { path: 'inventory', component: PropertiesListComponent },
    { path: 'tenancies', component: TenanciesListComponent },
    { path: 'revenue', component: RevenueComponent },
    {
      path: 'services',
      component: OperationalReportsComponent,
      data: { emphasizeService: true },
    },
    { path: 'reports', component: OperationalReportsComponent },
    ...sharedTail,
  ];

  const byRole: Record<UserRole, Routes> = {
    admin: adminChildren,
    owner: ownerChildren,
    tenant: tenantChildren,
    vtp: vtpChildren,
    society: societyChildren,
  };

  return byRole[role];
}