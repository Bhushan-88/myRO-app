namespace MyStayRo.Api.Dtos;

public record ProfileDto(
  Guid Id,
  string Email,
  string FullName,
  string Role,
  string? Phone,
  DateTime CreatedAtUtc);

public record LoginRequest(string Email, string Password);
public record ForgotPasswordRequest(string Email);
public record ResetPasswordRequest(string Email, string Code, string NewPassword);
public record LoginResponse(string Token, Guid UserId, string Email, string FullName, string Role);

public record RegisterRequest(string FullName, string Email, string Phone, string Role);
public record RegisterResponse(string Message, string OtpHint);

public record VerifyOtpRequest(string Email, string Code);
public record ActivateRequest(string Email, string Password);

public record PropertyDto(
  Guid Id,
  string ProjectName,
  string Building,
  string Unit,
  string Type,
  int SizeSqFt,
  string Furnishing,
  int Rent,
  string Status,
  string? VerificationRemarks);

public record ProjectDto(Guid Id, string Name, string City, int BuildingCount, int PropertyCount, bool SocietyFormed);

public record BuildingDto(Guid Id, string Name, string? Wing);

public record ProjectDetailDto(
  Guid Id,
  string Name,
  string City,
  bool SocietyFormed,
  DateTime? SocietyFormedEffectiveDate,
  IReadOnlyList<BuildingDto> Buildings);

public record UpsertProjectRequest(
  string Name,
  string City,
  bool SocietyFormed,
  DateTime? SocietyFormedEffectiveDate);

public record UpsertBuildingRequest(string Name, string? Wing);

public record EnquiryDto(
  Guid Id,
  Guid PropertyId,
  string PropertyLabel,
  string TenantName,
  string Status,
  DateTime CreatedAt,
  string? Message,
  string? AdminRemarks,
  DateTime? StatusUpdatedAt,
  string? AssignedAdminName,
  string ListingStatus);

public record EnquiryDetailDto(
  Guid Id,
  Guid PropertyId,
  string PropertyLabel,
  string ProjectName,
  string TenantName,
  string Status,
  DateTime CreatedAt,
  string? Message,
  string? AdminRemarks,
  DateTime? StatusUpdatedAt,
  int ProposedRent,
  string ListingStatus,
  Guid? AssignedAdminUserId,
  string? AssignedAdminName,
  string? PoliceVerificationStatus);

public record UpdateEnquiryStatusRequest(
  string Status,
  string? AdminRemarks,
  Guid? AssignedAdminUserId,
  string? PoliceVerificationStatus);

public record CreateEnquiryRequest(Guid PropertyId, string? Message, DateTime? PreferredMoveIn);

public record RentBandDto(
  Guid Id,
  Guid ProjectId,
  string ProjectName,
  string? Label,
  string? UnitType,
  int? MinSizeSqFt,
  int? MaxSizeSqFt,
  string? Furnishing,
  int MinRent,
  int MaxRent,
  DateTime UpdatedAtUtc);

public record UpsertRentBandRequest(
  Guid ProjectId,
  string? Label,
  string? UnitType,
  int? MinSizeSqFt,
  int? MaxSizeSqFt,
  string? Furnishing,
  int MinRent,
  int MaxRent);

public record RentBandLookupRequest(
  Guid ProjectId,
  string UnitType,
  int SizeSqFt,
  string Furnishing,
  int? ProposedRent);

public record RentBandLookupResult(
  bool BandsConfiguredForProject,
  bool MatchFound,
  int? MinRent,
  int? MaxRent,
  string? BandLabel,
  bool RentWithinBand);

public record VerificationDecisionRequest(string Decision, string? Remarks);

public record DashboardKpiDto(string Label, string Value, string Hint);
public record DashboardResponse(IReadOnlyList<DashboardKpiDto> Kpis);

public record AdminUserDto(Guid Id, string Email, string FullName, string Role, string? Phone, bool IsActive, DateTime CreatedAtUtc);

public record CreateAdminUserRequest(
  string Email,
  string FullName,
  string Role,
  string? Phone,
  string Password);

public record ConsentTextDto(string Version, string EffectiveDate, string Purpose, string Text);

public record OwnerConsentDto(
  Guid Id,
  Guid OwnerUserId,
  string OwnerName,
  string OwnerEmail,
  string Status,
  string ConsentVersion,
  string Purpose,
  DateTime? ConsentedAtUtc,
  DateTime? WithdrawalRequestedAtUtc,
  string? AdminRemarks);

public record RecordConsentRequest(bool Accepted, string? Version);

public record ConsentReviewRequest(string Decision, string? Remarks);

public record UpsertPropertyRequest(
  Guid ProjectId,
  Guid BuildingId,
  string UnitCode,
  string UnitType,
  int SizeSqFt,
  string Furnishing,
  int ProposedRent);

public record PropertyDetailDto(
  Guid Id,
  Guid ProjectId,
  string ProjectName,
  Guid? BuildingId,
  string Building,
  string Unit,
  string Type,
  int SizeSqFt,
  string Furnishing,
  int Rent,
  string Status,
  string? VerificationRemarks);

public record TenancyDto(
  Guid Id,
  Guid PropertyId,
  string PropertyLabel,
  string ProjectName,
  string TenantName,
  string? OwnerName,
  int AgreedRent,
  DateTime StartDateUtc,
  DateTime EndDateUtc,
  string Status,
  string AgreementStatus,
  DateTime? HandoverCompletedAtUtc,
  Guid? EnquiryId,
  string? RenewalOutcome,
  DateTime? RenewalOutcomeRecordedAtUtc,
  string? RenewalNotes);

public record ServiceTicketDto(
  Guid Id,
  Guid? PropertyId,
  string PropertyLabel,
  Guid? TenancyId,
  string RaisedByName,
  string RaisedByRole,
  string Category,
  string Subject,
  string? Description,
  string Status,
  Guid? AssignedAdminUserId,
  string? AssignedAdminName,
  string? AdminRemarks,
  DateTime CreatedAtUtc,
  DateTime UpdatedAtUtc);

public record CreateServiceTicketRequest(
  Guid? PropertyId,
  Guid? TenancyId,
  string Category,
  string Subject,
  string? Description);

public record UpdateServiceTicketRequest(
  string? Status,
  Guid? AssignedAdminUserId,
  string? AdminRemarks);

public record RenewalQueueItemDto(
  Guid TenancyId,
  string ProjectName,
  TenancyDto Tenancy,
  int DaysUntilEnd,
  int MilestoneDays,
  string RenewalOutcome,
  DateTime? RenewalOutcomeRecordedAtUtc,
  string? RenewalNotes);

public record RecordRenewalOutcomeRequest(string Outcome, string? Notes);

public record ExtendTenancyRequest(int ExtensionMonths, int? AgreedRent, string? Notes);

public record CompleteHandoverRequest(bool HandoverCompleted, string? AgreementStatus);

public record RevenueSummaryDto(
  int ActiveTenancyCount,
  int OccupiedUnitCount,
  int TotalFacilitationFee,
  int MyStayRoShare,
  int VtpShare,
  int SocietyShare);

public record RevenueProjectSummaryDto(
  Guid ProjectId,
  string ProjectName,
  bool SocietyFormed,
  DateTime? SocietyFormedEffectiveDate,
  int ActiveTenancies,
  int TotalFee,
  int MyStayRoShare,
  int VtpShare,
  int SocietyShare);

public record RevenueLineItemDto(
  Guid TenancyId,
  Guid ProjectId,
  string ProjectName,
  string PropertyLabel,
  int FeeBasis,
  string SplitMode,
  int MyStayRoShare,
  int VtpShare,
  int SocietyShare);

public record RevenueReportDto(
  RevenueSummaryDto Summary,
  IReadOnlyList<RevenueProjectSummaryDto> ByProject,
  IReadOnlyList<RevenueLineItemDto> Lines);

public record LabelCountDto(string Label, int Count);

public record ProjectInventoryDto(
  Guid ProjectId,
  string ProjectName,
  int TotalUnits,
  int Available,
  int Occupied,
  int InVerification);

public record InventoryReportSectionDto(
  int TotalUnits,
  IReadOnlyList<LabelCountDto> ByListingStatus,
  IReadOnlyList<ProjectInventoryDto> ByProject);

public record LeasingReportSectionDto(
  int OpenEnquiries,
  int ClosedSuccessful,
  int ActiveTenancies,
  IReadOnlyList<LabelCountDto> EnquiriesByStatus);

public record OperationalWorkflowDto(
  int PendingVerification,
  int DocumentsPendingReview,
  int OpenServiceTickets,
  int RenewalsDueWithin90Days,
  int PoliceVerificationPending);

public record ServiceReportSectionDto(
  int TotalTickets,
  int OpenTickets,
  IReadOnlyList<LabelCountDto> ByStatus);

public record OperationalReportDto(
  DateTime GeneratedAtUtc,
  InventoryReportSectionDto Inventory,
  LeasingReportSectionDto Leasing,
  OperationalWorkflowDto Workflow,
  ServiceReportSectionDto Service);

public record ActivityEventDto(
  DateTime OccurredAtUtc,
  string Category,
  string Summary,
  string? ActorName,
  string EntityType,
  Guid? EntityId);

public record LeasingProgressStepDto(string Id, string Label, string State);

public record TenantLeasingProgressDto(
  Guid EnquiryId,
  string PropertyLabel,
  string EnquiryStatus,
  string? PoliceVerificationStatus,
  int DocumentsUploaded,
  int DocumentsApproved,
  bool HasActiveTenancy,
  IReadOnlyList<LeasingProgressStepDto> Steps);

public record DocumentDto(
  Guid Id,
  string DocumentType,
  string FileName,
  string ReviewStatus,
  string? ReviewRemarks,
  Guid? PropertyId,
  Guid? EnquiryId,
  string UploadedByName,
  string UploadedByRole,
  string? ContextLabel,
  DateTime CreatedAtUtc,
  DateTime? ReviewedAtUtc,
  bool FileStored);

public record RegisterDocumentRequest(
  string DocumentType,
  string FileName,
  Guid? PropertyId,
  Guid? EnquiryId);

public record DocumentReviewRequest(string Decision, string? Remarks);

public record PropertyDiscoveryDetailDto(
  Guid Id,
  Guid ProjectId,
  string ProjectName,
  string ProjectCity,
  Guid? BuildingId,
  string Building,
  string? BuildingWing,
  string Unit,
  string Type,
  int SizeSqFt,
  string Furnishing,
  int Rent,
  string Status);

public record PropertyVerificationDetailDto(
  Guid Id,
  Guid ProjectId,
  string ProjectName,
  Guid? BuildingId,
  string Building,
  string Unit,
  string Type,
  int SizeSqFt,
  string Furnishing,
  int Rent,
  string Status,
  string? VerificationRemarks,
  DateTime UpdatedAtUtc,
  Guid? OwnerUserId,
  string? OwnerName,
  string? OwnerEmail,
  bool OwnerHasActiveConsent);