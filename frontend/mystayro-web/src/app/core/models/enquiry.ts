export type EnquiryStatus =
  | 'New'
  | 'Contact Pending'
  | 'Contacted'
  | 'Interested'
  | 'Documentation Pending'
  | 'Agreement in Progress'
  | 'Closed — Successful'
  | 'Closed — Unsuccessful'
  | 'Cancelled';

export interface Enquiry {
  id: string;
  propertyId: string;
  propertyLabel: string;
  tenantName: string;
  status: EnquiryStatus;
  createdAt: string;
}