import { UserRole } from '../models/user-role';

export interface NavItem {
  label: string;
  path: string;
}

/** Navigation aligned to MyStayRo_Application_Flowchart.pdf and spec §7. */
export const NAV_BY_ROLE: Record<UserRole, NavItem[]> = {
  admin: [
    { label: 'Dashboard', path: '' },
    { label: 'Users & permissions', path: 'users' },
    { label: 'Owner consent queue', path: 'consent' },
    { label: 'Projects & buildings', path: 'projects' },
    { label: 'Property inventory', path: 'properties' },
    { label: 'Listing verification', path: 'verification' },
    { label: 'Rent bands', path: 'rent-bands' },
    { label: 'Enquiries / leads', path: 'enquiries' },
    { label: 'Document review', path: 'documents' },
    { label: 'Police verification', path: 'police-verification' },
    { label: 'Agreement & handover', path: 'leasing' },
    { label: 'Tenancies', path: 'tenancies' },
    { label: 'Service tickets', path: 'tickets' },
    { label: 'Renewals', path: 'renewals' },
    { label: 'Revenue', path: 'revenue' },
    { label: 'Operational reports', path: 'reports' },
    { label: 'Audit', path: 'audit' },
  ],
  owner: [
    { label: 'Dashboard', path: '' },
    { label: 'My properties', path: 'properties' },
    { label: 'Create listing', path: 'listing/new' },
    { label: 'Upload photos & docs', path: 'uploads' },
    { label: 'Enquiries', path: 'enquiries' },
    { label: 'Consent & withdraw', path: 'consent' },
    { label: 'Tenancy detail', path: 'tenancy' },
    { label: 'Renewal alerts', path: 'renewals' },
    { label: 'Service requests', path: 'services' },
  ],
  tenant: [
    { label: 'Discover homes', path: 'discover' },
    { label: 'My enquiries', path: 'enquiries' },
    { label: 'Documents', path: 'documents' },
    { label: 'Leasing progress', path: 'leasing-progress' },
    { label: 'Active tenancy', path: 'tenancy' },
    { label: 'Service requests', path: 'services' },
    { label: 'Renewals', path: 'renewals' },
  ],
  vtp: [
    { label: 'Dashboard', path: '' },
    { label: 'Projects / buildings', path: 'projects' },
    { label: 'Inventory summary', path: 'inventory' },
    { label: 'Leasing progress', path: 'leasing' },
    { label: 'Service summary', path: 'services' },
    { label: 'Revenue reports', path: 'revenue' },
  ],
  society: [
    { label: 'Dashboard', path: '' },
    { label: 'Inventory & leasing', path: 'inventory' },
    { label: 'Tenancy / process status', path: 'tenancies' },
    { label: 'Revenue share', path: 'revenue' },
    { label: 'Resident services', path: 'services' },
    { label: 'Reports', path: 'reports' },
  ],
};