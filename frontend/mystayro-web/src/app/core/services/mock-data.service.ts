import { Injectable } from '@angular/core';
import { Enquiry } from '../models/enquiry';
import { Property } from '../models/property';

@Injectable({ providedIn: 'root' })
export class MockDataService {
  readonly projects = [
    { id: 'p1', name: 'Green Valley Residency', city: 'Pune', buildings: 4, units: 320 },
    { id: 'p2', name: 'Skyline Heights', city: 'Mumbai', buildings: 2, units: 180 },
  ];

  readonly properties: Property[] = [
    {
      id: 'pr1',
      projectName: 'Green Valley Residency',
      building: 'Tower A',
      unit: 'A-1204',
      type: '2 BHK',
      sizeSqFt: 980,
      furnishing: 'Semi-furnished',
      rent: 25000,
      status: 'Available',
    },
    {
      id: 'pr2',
      projectName: 'Green Valley Residency',
      building: 'Tower B',
      unit: 'B-805',
      type: '3 BHK',
      sizeSqFt: 1250,
      furnishing: 'Fully furnished',
      rent: 32000,
      status: 'Pending Verification',
    },
    {
      id: 'pr3',
      projectName: 'Skyline Heights',
      building: 'Wing 1',
      unit: 'W1-502',
      type: '1 BHK',
      sizeSqFt: 620,
      furnishing: 'Unfurnished',
      rent: 18000,
      status: 'Available',
    },
  ];

  readonly enquiries: Enquiry[] = [
    {
      id: 'e1',
      propertyId: 'pr1',
      propertyLabel: 'Tower A · A-1204',
      tenantName: 'Anita Deshmukh',
      status: 'New',
      createdAt: '2026-12-01',
    },
    {
      id: 'e2',
      propertyId: 'pr3',
      propertyLabel: 'Wing 1 · W1-502',
      tenantName: 'Rahul Mehta',
      status: 'Documentation Pending',
      createdAt: '2026-11-28',
    },
  ];

  readonly kpis = {
    admin: [
      { label: 'Active listings', value: '42', hint: 'Verified & available' },
      { label: 'Open enquiries', value: '18', hint: 'Requires follow-up' },
      { label: 'Pending verification', value: '7', hint: 'Property queue' },
      { label: 'Renewals (30d)', value: '5', hint: 'Milestones due' },
    ],
    owner: [
      { label: 'My properties', value: '2', hint: 'Managed listings' },
      { label: 'Active enquiries', value: '3', hint: 'On your units' },
      { label: 'Consent status', value: 'Active', hint: 'v1.2 — 2026-10-15' },
      { label: 'Renewal alert', value: '60 days', hint: 'Tower A · A-1204' },
    ],
    tenant: [
      { label: 'My enquiries', value: '2', hint: 'In progress' },
      { label: 'Documents', value: '1 pending', hint: 'Upload ID proof' },
      { label: 'Verification', value: 'In progress', hint: 'Police check' },
      { label: 'Active tenancy', value: '—', hint: 'No active lease' },
    ],
    vtp: [
      { label: 'Project inventory', value: '320', hint: 'Green Valley' },
      { label: 'Leased units', value: '48', hint: '15% occupancy' },
      { label: 'Open tickets', value: '6', hint: 'Service summary' },
      { label: 'Revenue (YTD)', value: '₹4.2L', hint: 'Facilitation share' },
    ],
    society: [
      { label: 'Occupied units', value: '48', hint: 'Managed program' },
      { label: 'In leasing', value: '12', hint: 'Pipeline' },
      { label: 'Revenue share', value: '₹85K', hint: 'Post-formation split' },
      { label: 'Service tickets', value: '4', hint: 'Open resident issues' },
    ],
  };

  getAvailableProperties(): Property[] {
    return this.properties.filter((p) => p.status === 'Available');
  }
}