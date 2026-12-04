export type ListingStatus =
  | 'Draft'
  | 'Pending Verification'
  | 'Changes Required'
  | 'Verified'
  | 'Available'
  | 'Enquiry Received'
  | 'In Leasing Process'
  | 'Occupied'
  | 'Unavailable'
  | 'Withdrawn';

export interface Property {
  id: string;
  projectName: string;
  building: string;
  unit: string;
  type: string;
  sizeSqFt: number;
  furnishing: 'Unfurnished' | 'Semi-furnished' | 'Fully furnished';
  rent: number;
  status: ListingStatus;
  imageUrl?: string;
}