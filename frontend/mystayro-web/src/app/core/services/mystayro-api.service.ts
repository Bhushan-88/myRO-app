import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { UserRole } from '../models/user-role';

export interface PropertySearchFilters {
  availableOnly?: boolean;
  city?: string;
  projectId?: string;
  minRent?: number;
  maxRent?: number;
  furnishing?: string;
  unitType?: string;
  minSizeSqFt?: number;
  maxSizeSqFt?: number;
}

export interface ApiPropertyDto {
  id: string;
  projectName: string;
  building: string;
  unit: string;
  type: string;
  sizeSqFt: number;
  furnishing: string;
  rent: number;
  status: string;
  verificationRemarks?: string | null;
}

export interface ApiPropertyDetailDto extends ApiPropertyDto {
  projectId: string;
  buildingId?: string | null;
}

export interface ApiPropertyDiscoveryDetailDto extends ApiPropertyDto {
  projectId: string;
  projectCity: string;
  buildingId?: string | null;
  buildingWing?: string | null;
}

export interface ApiPropertyVerificationDetailDto extends ApiPropertyDetailDto {
  updatedAtUtc: string;
  ownerUserId?: string | null;
  ownerName?: string | null;
  ownerEmail?: string | null;
  ownerHasActiveConsent: boolean;
}

export interface ApiProjectDto {
  id: string;
  name: string;
  city: string;
  buildingCount: number;
  propertyCount: number;
  societyFormed: boolean;
}

export interface ApiProjectDetailDto {
  id: string;
  name: string;
  city: string;
  societyFormed: boolean;
  societyFormedEffectiveDate?: string | null;
  buildings: { id: string; name: string; wing?: string | null }[];
}

export interface ApiBuildingDto {
  id: string;
  name: string;
  wing?: string | null;
}

export interface ApiEnquiryDto {
  id: string;
  propertyId: string;
  propertyLabel: string;
  tenantName: string;
  status: string;
  createdAt: string;
  message?: string | null;
  adminRemarks?: string | null;
  statusUpdatedAt?: string | null;
  assignedAdminName?: string | null;
  listingStatus: string;
  policeVerificationStatus?: string | null;
}

export interface ApiEnquiryDetailDto extends ApiEnquiryDto {
  projectName: string;
  proposedRent: number;
  assignedAdminUserId?: string | null;
}

export interface ApiRentBandDto {
  id: string;
  projectId: string;
  projectName: string;
  label?: string | null;
  unitType?: string | null;
  minSizeSqFt?: number | null;
  maxSizeSqFt?: number | null;
  furnishing?: string | null;
  minRent: number;
  maxRent: number;
  updatedAtUtc: string;
}

export interface ApiRevenueSummaryDto {
  activeTenancyCount: number;
  occupiedUnitCount: number;
  totalFacilitationFee: number;
  myStayRoShare: number;
  vtpShare: number;
  societyShare: number;
}

export interface ApiRevenueProjectSummaryDto {
  projectId: string;
  projectName: string;
  societyFormed: boolean;
  societyFormedEffectiveDate?: string | null;
  activeTenancies: number;
  totalFee: number;
  myStayRoShare: number;
  vtpShare: number;
  societyShare: number;
}

export interface ApiRevenueLineItemDto {
  tenancyId: string;
  projectId: string;
  projectName: string;
  propertyLabel: string;
  feeBasis: number;
  splitMode: string;
  myStayRoShare: number;
  vtpShare: number;
  societyShare: number;
}

export interface ApiRevenueReportDto {
  summary: ApiRevenueSummaryDto;
  byProject: ApiRevenueProjectSummaryDto[];
  lines: ApiRevenueLineItemDto[];
}

export interface ApiLabelCountDto {
  label: string;
  count: number;
}

export interface ApiProjectInventoryDto {
  projectId: string;
  projectName: string;
  totalUnits: number;
  available: number;
  occupied: number;
  inVerification: number;
}

export interface ApiLeasingProgressStepDto {
  id: string;
  label: string;
  state: string;
}

export interface ApiTenantLeasingProgressDto {
  enquiryId: string;
  propertyLabel: string;
  enquiryStatus: string;
  policeVerificationStatus?: string | null;
  documentsUploaded: number;
  documentsApproved: number;
  hasActiveTenancy: boolean;
  steps: ApiLeasingProgressStepDto[];
}

export interface ApiActivityEventDto {
  occurredAtUtc: string;
  category: string;
  summary: string;
  actorName?: string | null;
  entityType: string;
  entityId?: string | null;
}

export interface ApiOperationalReportDto {
  generatedAtUtc: string;
  inventory: {
    totalUnits: number;
    byListingStatus: ApiLabelCountDto[];
    byProject: ApiProjectInventoryDto[];
  };
  leasing: {
    openEnquiries: number;
    closedSuccessful: number;
    activeTenancies: number;
    enquiriesByStatus: ApiLabelCountDto[];
  };
  workflow: {
    pendingVerification: number;
    documentsPendingReview: number;
    openServiceTickets: number;
    renewalsDueWithin90Days: number;
    policeVerificationPending: number;
  };
  service: {
    totalTickets: number;
    openTickets: number;
    byStatus: ApiLabelCountDto[];
  };
}

export interface ApiTenancyDto {
  id: string;
  propertyId: string;
  propertyLabel: string;
  projectName: string;
  tenantName: string;
  ownerName?: string | null;
  agreedRent: number;
  startDateUtc: string;
  endDateUtc: string;
  status: string;
  agreementStatus: string;
  handoverCompletedAtUtc?: string | null;
  enquiryId?: string | null;
  renewalOutcome?: string | null;
  renewalOutcomeRecordedAtUtc?: string | null;
  renewalNotes?: string | null;
}

export interface ApiServiceTicketDto {
  id: string;
  propertyId?: string | null;
  propertyLabel: string;
  tenancyId?: string | null;
  raisedByName: string;
  raisedByRole: string;
  category: string;
  subject: string;
  description?: string | null;
  status: string;
  assignedAdminUserId?: string | null;
  assignedAdminName?: string | null;
  adminRemarks?: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface ApiRenewalQueueItemDto {
  tenancyId: string;
  projectName: string;
  tenancy: ApiTenancyDto;
  daysUntilEnd: number;
  milestoneDays: number;
  renewalOutcome: string;
  renewalOutcomeRecordedAtUtc?: string | null;
  renewalNotes?: string | null;
}

export interface ApiDocumentDto {
  id: string;
  documentType: string;
  fileName: string;
  reviewStatus: string;
  reviewRemarks?: string | null;
  propertyId?: string | null;
  enquiryId?: string | null;
  uploadedByName: string;
  uploadedByRole: string;
  contextLabel?: string | null;
  createdAtUtc: string;
  reviewedAtUtc?: string | null;
  fileStored: boolean;
}

export interface ApiRentBandLookupResult {
  bandsConfiguredForProject: boolean;
  matchFound: boolean;
  minRent?: number | null;
  maxRent?: number | null;
  bandLabel?: string | null;
  rentWithinBand: boolean;
}

export interface ApiKpiDto {
  label: string;
  value: string;
  hint: string;
}

export interface LoginResponse {
  token: string;
  userId: string;
  email: string;
  fullName: string;
  role: UserRole;
}

export interface ApiOwnerConsentDto {
  id: string;
  ownerUserId: string;
  ownerName: string;
  ownerEmail: string;
  status: string;
  consentVersion: string;
  purpose: string;
  consentedAtUtc?: string | null;
  withdrawalRequestedAtUtc?: string | null;
  adminRemarks?: string | null;
}

export interface ApiAdminUserDto {
  id: string;
  email: string;
  fullName: string;
  role: UserRole;
  phone?: string | null;
  isActive: boolean;
  createdAtUtc: string;
}

@Injectable({ providedIn: 'root' })
export class MystayroApiService {
  private readonly http = inject(HttpClient);
  private readonly base = environment.apiUrl;

  login(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.base}/auth/login`, { email, password });
  }

  register(body: {
    fullName: string;
    email: string;
    phone: string;
    role: UserRole;
  }): Observable<{ message: string; otpHint: string }> {
    return this.http.post<{ message: string; otpHint: string }>(`${this.base}/auth/register`, body);
  }

  verifyOtp(email: string, code: string): Observable<{ verified: boolean }> {
    return this.http.post<{ verified: boolean }>(`${this.base}/auth/verify-otp`, { email, code });
  }

  activate(email: string, password: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.base}/auth/activate`, { email, password });
  }

  forgotPassword(email: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.base}/auth/forgot-password`, { email });
  }

  verifyResetOtp(email: string, code: string): Observable<{ verified: boolean }> {
    return this.http.post<{ verified: boolean }>(`${this.base}/auth/verify-reset-otp`, { email, code });
  }

  resetPassword(email: string, code: string, newPassword: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>(`${this.base}/auth/reset-password`, {
      email,
      code,
      newPassword,
    });
  }

  getOwnerProperties(): Observable<ApiPropertyDto[]> {
    return this.http.get<ApiPropertyDto[]>(`${this.base}/owner/properties`);
  }

  getOwnerProperty(id: string): Observable<ApiPropertyDetailDto> {
    return this.http.get<ApiPropertyDetailDto>(`${this.base}/owner/properties/${id}`);
  }

  getOwnerConsentStatus(): Observable<{ hasActiveConsent: boolean }> {
    return this.http.get<{ hasActiveConsent: boolean }>(`${this.base}/owner/properties/consent-status`);
  }

  createOwnerProperty(body: {
    projectId: string;
    buildingId: string;
    unitCode: string;
    unitType: string;
    sizeSqFt: number;
    furnishing: string;
    proposedRent: number;
  }): Observable<ApiPropertyDetailDto> {
    return this.http.post<ApiPropertyDetailDto>(`${this.base}/owner/properties`, body);
  }

  updateOwnerProperty(
    id: string,
    body: {
      projectId: string;
      buildingId: string;
      unitCode: string;
      unitType: string;
      sizeSqFt: number;
      furnishing: string;
      proposedRent: number;
    }
  ): Observable<ApiPropertyDetailDto> {
    return this.http.put<ApiPropertyDetailDto>(`${this.base}/owner/properties/${id}`, body);
  }

  submitOwnerProperty(id: string): Observable<ApiPropertyDetailDto> {
    return this.http.post<ApiPropertyDetailDto>(`${this.base}/owner/properties/${id}/submit`, {});
  }

  getProjectBuildings(projectId: string): Observable<{ id: string; name: string; wing?: string | null }[]> {
    return this.http.get<{ id: string; name: string; wing?: string | null }[]>(
      `${this.base}/projects/${projectId}/buildings`
    );
  }

  getProperties(availableOnly?: boolean): Observable<ApiPropertyDto[]> {
    return this.searchProperties(availableOnly ? { availableOnly: true } : {});
  }

  searchProperties(filters: PropertySearchFilters = {}): Observable<ApiPropertyDto[]> {
    let params = new HttpParams();
    if (filters.availableOnly) {
      params = params.set('availableOnly', 'true');
    }
    if (filters.city) {
      params = params.set('city', filters.city);
    }
    if (filters.projectId) {
      params = params.set('projectId', filters.projectId);
    }
    if (filters.minRent != null) {
      params = params.set('minRent', filters.minRent);
    }
    if (filters.maxRent != null) {
      params = params.set('maxRent', filters.maxRent);
    }
    if (filters.furnishing) {
      params = params.set('furnishing', filters.furnishing);
    }
    if (filters.unitType) {
      params = params.set('unitType', filters.unitType);
    }
    if (filters.minSizeSqFt != null) {
      params = params.set('minSizeSqFt', filters.minSizeSqFt);
    }
    if (filters.maxSizeSqFt != null) {
      params = params.set('maxSizeSqFt', filters.maxSizeSqFt);
    }
    return this.http.get<ApiPropertyDto[]>(`${this.base}/properties`, { params });
  }

  getProperty(id: string): Observable<ApiPropertyDto> {
    return this.http.get<ApiPropertyDto>(`${this.base}/properties/${id}`);
  }

  getDiscoveryProperty(id: string): Observable<ApiPropertyDiscoveryDetailDto> {
    return this.http.get<ApiPropertyDiscoveryDetailDto>(`${this.base}/properties/${id}`);
  }

  getVerificationQueue(): Observable<ApiPropertyDto[]> {
    return this.http.get<ApiPropertyDto[]>(`${this.base}/admin/properties/verification-queue`);
  }

  getVerificationProperty(id: string): Observable<ApiPropertyVerificationDetailDto> {
    return this.http.get<ApiPropertyVerificationDetailDto>(`${this.base}/admin/properties/${id}`);
  }

  verifyProperty(id: string, decision: 'approve' | 'reject', remarks?: string): Observable<ApiPropertyDto> {
    return this.http.post<ApiPropertyDto>(`${this.base}/admin/properties/${id}/verification`, {
      decision,
      remarks,
    });
  }

  getProjects(): Observable<ApiProjectDto[]> {
    return this.http.get<ApiProjectDto[]>(`${this.base}/projects`);
  }

  getProject(id: string): Observable<ApiProjectDetailDto> {
    return this.http.get<ApiProjectDetailDto>(`${this.base}/projects/${id}`);
  }

  createProject(body: {
    name: string;
    city: string;
    societyFormed: boolean;
    societyFormedEffectiveDate?: string | null;
  }): Observable<ApiProjectDetailDto> {
    return this.http.post<ApiProjectDetailDto>(`${this.base}/admin/projects`, body);
  }

  updateProject(
    id: string,
    body: {
      name: string;
      city: string;
      societyFormed: boolean;
      societyFormedEffectiveDate?: string | null;
    }
  ): Observable<ApiProjectDetailDto> {
    return this.http.put<ApiProjectDetailDto>(`${this.base}/admin/projects/${id}`, body);
  }

  deleteProject(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/admin/projects/${id}`);
  }

  createBuilding(projectId: string, body: { name: string; wing?: string }): Observable<ApiBuildingDto> {
    return this.http.post<ApiBuildingDto>(`${this.base}/admin/projects/${projectId}/buildings`, body);
  }

  updateBuilding(id: string, body: { name: string; wing?: string }): Observable<ApiBuildingDto> {
    return this.http.put<ApiBuildingDto>(`${this.base}/admin/buildings/${id}`, body);
  }

  deleteBuilding(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/admin/buildings/${id}`);
  }

  getDocuments(params?: { enquiryId?: string; propertyId?: string }): Observable<ApiDocumentDto[]> {
    let httpParams = new HttpParams();
    if (params?.enquiryId) {
      httpParams = httpParams.set('enquiryId', params.enquiryId);
    }
    if (params?.propertyId) {
      httpParams = httpParams.set('propertyId', params.propertyId);
    }
    return this.http.get<ApiDocumentDto[]>(`${this.base}/documents`, { params: httpParams });
  }

  registerDocument(body: {
    documentType: string;
    fileName: string;
    enquiryId?: string;
    propertyId?: string;
  }): Observable<ApiDocumentDto> {
    return this.http.post<ApiDocumentDto>(`${this.base}/documents`, body);
  }

  uploadDocument(
    file: File,
    documentType: string,
    options?: { enquiryId?: string; propertyId?: string }
  ): Observable<ApiDocumentDto> {
    const form = new FormData();
    form.append('file', file);
    form.append('documentType', documentType);
    if (options?.enquiryId) {
      form.append('enquiryId', options.enquiryId);
    }
    if (options?.propertyId) {
      form.append('propertyId', options.propertyId);
    }
    return this.http.post<ApiDocumentDto>(`${this.base}/documents/upload`, form);
  }

  downloadDocument(id: string): Observable<Blob> {
    return this.http.get(`${this.base}/documents/${id}/content`, { responseType: 'blob' });
  }

  getDocumentReviewQueue(): Observable<ApiDocumentDto[]> {
    return this.http.get<ApiDocumentDto[]>(`${this.base}/admin/documents/review-queue`);
  }

  reviewDocument(id: string, decision: 'approve' | 'reject', remarks?: string): Observable<ApiDocumentDto> {
    return this.http.post<ApiDocumentDto>(`${this.base}/admin/documents/${id}/review`, {
      decision,
      remarks,
    });
  }

  getTenantLeasingProgress(): Observable<ApiTenantLeasingProgressDto[]> {
    return this.http.get<ApiTenantLeasingProgressDto[]>(`${this.base}/leasing-progress`);
  }

  getAuditActivity(limit = 50): Observable<ApiActivityEventDto[]> {
    const params = new HttpParams().set('limit', limit);
    return this.http.get<ApiActivityEventDto[]>(`${this.base}/admin/audit/activity`, { params });
  }

  getOperationalReport(projectId?: string): Observable<ApiOperationalReportDto> {
    let params = new HttpParams();
    if (projectId) {
      params = params.set('projectId', projectId);
    }
    return this.http.get<ApiOperationalReportDto>(`${this.base}/reports/operational`, { params });
  }

  getRevenueReport(projectId?: string): Observable<ApiRevenueReportDto> {
    let params = new HttpParams();
    if (projectId) {
      params = params.set('projectId', projectId);
    }
    return this.http.get<ApiRevenueReportDto>(`${this.base}/revenue/report`, { params });
  }

  getAdminRevenueReport(projectId?: string): Observable<ApiRevenueReportDto> {
    let params = new HttpParams();
    if (projectId) {
      params = params.set('projectId', projectId);
    }
    return this.http.get<ApiRevenueReportDto>(`${this.base}/admin/revenue/report`, { params });
  }

  getServiceTickets(): Observable<ApiServiceTicketDto[]> {
    return this.http.get<ApiServiceTicketDto[]>(`${this.base}/servicetickets`);
  }

  getServiceTicketCategories(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/servicetickets/categories`);
  }

  getServiceTicketStatuses(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/servicetickets/statuses`);
  }

  createServiceTicket(body: {
    propertyId?: string;
    tenancyId?: string;
    category: string;
    subject: string;
    description?: string;
  }): Observable<ApiServiceTicketDto> {
    return this.http.post<ApiServiceTicketDto>(`${this.base}/servicetickets`, body);
  }

  updateServiceTicket(
    id: string,
    body: { status?: string; assignedAdminUserId?: string | null; adminRemarks?: string }
  ): Observable<ApiServiceTicketDto> {
    return this.http.patch<ApiServiceTicketDto>(`${this.base}/admin/service-tickets/${id}`, body);
  }

  getRenewalQueue(): Observable<ApiRenewalQueueItemDto[]> {
    return this.http.get<ApiRenewalQueueItemDto[]>(`${this.base}/renewals/queue`);
  }

  getRenewalOutcomes(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/renewals/outcomes`);
  }

  recordRenewalOutcome(tenancyId: string, outcome: string, notes?: string): Observable<ApiRenewalQueueItemDto> {
    return this.http.patch<ApiRenewalQueueItemDto>(`${this.base}/renewals/tenancies/${tenancyId}/outcome`, {
      outcome,
      notes,
    });
  }

  extendTenancy(
    tenancyId: string,
    body: { extensionMonths?: number; agreedRent?: number; notes?: string }
  ): Observable<ApiTenancyDto> {
    return this.http.post<ApiTenancyDto>(`${this.base}/admin/renewals/tenancies/${tenancyId}/extend`, body);
  }

  getTenancies(): Observable<ApiTenancyDto[]> {
    return this.http.get<ApiTenancyDto[]>(`${this.base}/tenancies`);
  }

  getTenancy(id: string): Observable<ApiTenancyDto> {
    return this.http.get<ApiTenancyDto>(`${this.base}/tenancies/${id}`);
  }

  endTenancy(id: string): Observable<ApiTenancyDto> {
    return this.http.post<ApiTenancyDto>(`${this.base}/admin/tenancies/${id}/end`, {});
  }

  getEnquiries(): Observable<ApiEnquiryDto[]> {
    return this.http.get<ApiEnquiryDto[]>(`${this.base}/enquiries`);
  }

  getEnquiry(id: string): Observable<ApiEnquiryDetailDto> {
    return this.http.get<ApiEnquiryDetailDto>(`${this.base}/enquiries/${id}`);
  }

  getEnquiryStatuses(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/enquiries/statuses`);
  }

  updateEnquiryStatus(
    id: string,
    status: string,
    adminRemarks?: string,
    assignedAdminUserId?: string,
    policeVerificationStatus?: string
  ): Observable<ApiEnquiryDetailDto> {
    return this.http.patch<ApiEnquiryDetailDto>(`${this.base}/enquiries/${id}`, {
      status,
      adminRemarks,
      assignedAdminUserId: assignedAdminUserId || null,
      policeVerificationStatus: policeVerificationStatus ?? null,
    });
  }

  getPoliceVerificationQueue(): Observable<ApiEnquiryDto[]> {
    return this.http.get<ApiEnquiryDto[]>(`${this.base}/enquiries/police-verification-queue`);
  }

  getPoliceVerificationStatuses(): Observable<string[]> {
    return this.http.get<string[]>(`${this.base}/enquiries/police-verification-statuses`);
  }

  createEnquiry(propertyId: string, message?: string): Observable<ApiEnquiryDto> {
    return this.http.post<ApiEnquiryDto>(`${this.base}/enquiries`, { propertyId, message });
  }

  getRentBands(projectId?: string): Observable<ApiRentBandDto[]> {
    let params = new HttpParams();
    if (projectId) {
      params = params.set('projectId', projectId);
    }
    return this.http.get<ApiRentBandDto[]>(`${this.base}/rent-bands`, { params });
  }

  lookupRentBand(body: {
    projectId: string;
    unitType: string;
    sizeSqFt: number;
    furnishing: string;
    proposedRent?: number;
  }): Observable<ApiRentBandLookupResult> {
    return this.http.post<ApiRentBandLookupResult>(`${this.base}/rent-bands/lookup`, body);
  }

  createRentBand(body: {
    projectId: string;
    label?: string;
    unitType?: string;
    minSizeSqFt?: number;
    maxSizeSqFt?: number;
    furnishing?: string;
    minRent: number;
    maxRent: number;
  }): Observable<ApiRentBandDto> {
    return this.http.post<ApiRentBandDto>(`${this.base}/admin/rent-bands`, body);
  }

  updateRentBand(
    id: string,
    body: {
      projectId: string;
      label?: string;
      unitType?: string;
      minSizeSqFt?: number;
      maxSizeSqFt?: number;
      furnishing?: string;
      minRent: number;
      maxRent: number;
    }
  ): Observable<ApiRentBandDto> {
    return this.http.put<ApiRentBandDto>(`${this.base}/admin/rent-bands/${id}`, body);
  }

  deleteRentBand(id: string): Observable<void> {
    return this.http.delete<void>(`${this.base}/admin/rent-bands/${id}`);
  }

  getProfile(): Observable<{
    id: string;
    email: string;
    fullName: string;
    role: string;
    phone?: string | null;
    createdAtUtc: string;
  }> {
    return this.http.get<{
      id: string;
      email: string;
      fullName: string;
      role: string;
      phone?: string | null;
      createdAtUtc: string;
    }>(`${this.base}/account/profile`);
  }

  getDashboardKpis(): Observable<{ kpis: ApiKpiDto[] }> {
    return this.http.get<{ kpis: ApiKpiDto[] }>(`${this.base}/dashboard/kpis`);
  }

  getAdminUsers(): Observable<ApiAdminUserDto[]> {
    return this.http.get<ApiAdminUserDto[]>(`${this.base}/admin/users`);
  }

  getConsentText(): Observable<{ version: string; effectiveDate: string; purpose: string; text: string }> {
    return this.http.get<{ version: string; effectiveDate: string; purpose: string; text: string }>(
      `${this.base}/consent/text`
    );
  }

  getMyConsent(): Observable<ApiOwnerConsentDto> {
    return this.http.get<ApiOwnerConsentDto>(`${this.base}/consent/me`);
  }

  recordConsent(version: string): Observable<ApiOwnerConsentDto> {
    return this.http.post<ApiOwnerConsentDto>(`${this.base}/consent/record`, { accepted: true, version });
  }

  requestConsentWithdrawal(): Observable<ApiOwnerConsentDto> {
    return this.http.post<ApiOwnerConsentDto>(`${this.base}/consent/withdraw`, {});
  }

  getAdminConsentQueue(): Observable<ApiOwnerConsentDto[]> {
    return this.http.get<ApiOwnerConsentDto[]>(`${this.base}/admin/consent`);
  }

  reviewConsent(id: string, decision: 'approve' | 'reject', remarks?: string): Observable<ApiOwnerConsentDto> {
    return this.http.post<ApiOwnerConsentDto>(`${this.base}/admin/consent/${id}/review`, {
      decision,
      remarks,
    });
  }

  createAdminUser(body: {
    email: string;
    fullName: string;
    role: UserRole;
    phone?: string;
    password: string;
  }): Observable<ApiAdminUserDto> {
    return this.http.post<ApiAdminUserDto>(`${this.base}/admin/users`, body);
  }
}