using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DocumentsController(
  MyStayRoDbContext db,
  LocalDocumentStorageService storage,
  AuditRecorder audit) : ControllerBase
{
  [HttpPost("upload")]
  [RequestSizeLimit(10_485_760)]
  public async Task<ActionResult<DocumentDto>> Upload(
    IFormFile file,
    [FromForm] string documentType,
    [FromForm] Guid? enquiryId,
    [FromForm] Guid? propertyId,
    CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    if (file is null || string.IsNullOrWhiteSpace(documentType))
    {
      return BadRequest(new { message = "File and document type are required." });
    }

    try
    {
      var created = await CreateDocumentAsync(
        userId,
        User.FindFirstValue("role") ?? "",
        documentType.Trim(),
        file.FileName,
        await storage.SaveAsync(file, userId, ct),
        enquiryId,
        propertyId,
        ct);
      return Ok(Map(created));
    }
    catch (InvalidOperationException ex)
    {
      return BadRequest(new { message = ex.Message });
    }
  }

  [HttpGet("{id:guid}/content")]
  public async Task<IActionResult> Download(Guid id, CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    var doc = await db.Documents.AsNoTracking()
      .Include(d => d.Enquiry).ThenInclude(e => e!.Property)
      .Include(d => d.Property)
      .FirstOrDefaultAsync(d => d.Id == id, ct);

    if (doc is null || !CanAccess(doc, role, userId))
    {
      return NotFound();
    }

    var path = storage.ResolveReadPath(doc.StorageKey);
    if (path is null)
    {
      return NotFound(new { message = "No stored file for this record (metadata-only upload)." });
    }

    return PhysicalFile(path, ContentTypeFor(doc.FileName), doc.FileName);
  }
  [HttpGet]
  public async Task<ActionResult<IReadOnlyList<DocumentDto>>> List(
    [FromQuery] Guid? enquiryId,
    [FromQuery] Guid? propertyId,
    CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    IQueryable<DocumentRecord> query = db.Documents.AsNoTracking()
      .Include(d => d.UploadedBy)
      .Include(d => d.Property).ThenInclude(p => p!.Building)
      .Include(d => d.Enquiry).ThenInclude(e => e!.Property).ThenInclude(p => p!.Building);

    if (enquiryId is not null)
    {
      query = query.Where(d => d.EnquiryId == enquiryId);
    }

    if (propertyId is not null)
    {
      query = query.Where(d => d.PropertyId == propertyId);
    }

    if (role == "tenant")
    {
      query = query.Where(d => d.Enquiry!.TenantUserId == userId || d.UploadedByUserId == userId);
    }
    else if (role == "owner")
    {
      query = query.Where(d =>
        d.Property!.OwnerUserId == userId
        || d.Enquiry!.Property!.OwnerUserId == userId
        || d.UploadedByUserId == userId);
    }

    var list = await query.OrderByDescending(d => d.CreatedAtUtc).ToListAsync(ct);
    return Ok(list.Select(Map).ToList());
  }

  [HttpPost]
  public async Task<ActionResult<DocumentDto>> Register([FromBody] RegisterDocumentRequest body, CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var role = User.FindFirstValue("role") ?? "";
    if (string.IsNullOrWhiteSpace(body.DocumentType) || string.IsNullOrWhiteSpace(body.FileName))
    {
      return BadRequest(new { message = "Document type and file name are required." });
    }

    if (body.EnquiryId is null && body.PropertyId is null)
    {
      return BadRequest(new { message = "Link document to an enquiry or property." });
    }

    Guid? propertyId = body.PropertyId;
    Guid? enquiryId = body.EnquiryId;

    Enquiry? enquiryForStatus = null;
    if (enquiryId is not null)
    {
      var enquiry = await db.Enquiries
        .Include(e => e.Property)
        .FirstOrDefaultAsync(e => e.Id == enquiryId, ct);
      if (enquiry is null)
      {
        return NotFound();
      }

      if (role == "tenant" && enquiry.TenantUserId != userId)
      {
        return Forbid();
      }

      if (role == "owner" && enquiry.Property?.OwnerUserId != userId)
      {
        return Forbid();
      }

      propertyId ??= enquiry.PropertyId;
      enquiryForStatus = enquiry;
    }

    if (propertyId is not null && role == "owner")
    {
      var owned = await db.Properties.AsNoTracking()
        .AnyAsync(p => p.Id == propertyId && p.OwnerUserId == userId, ct);
      if (!owned)
      {
        return Forbid();
      }
    }

    if (role is not ("tenant" or "owner" or "admin"))
    {
      return Forbid();
    }

    var storageKey = $"simulated/{userId:N}/{LocalDocumentStorageService.SanitizeFileName(body.FileName.Trim())}";
    DocumentRecord loaded;
    try
    {
      loaded = await CreateDocumentAsync(
        userId,
        role,
        body.DocumentType.Trim(),
        body.FileName.Trim(),
        storageKey,
        enquiryId,
        propertyId,
        ct);
    }
    catch (UnauthorizedAccessException)
    {
      return Forbid();
    }

    return Ok(Map(loaded));
  }

  private async Task<DocumentRecord> CreateDocumentAsync(
    Guid userId,
    string role,
    string documentType,
    string fileName,
    string storageKey,
    Guid? enquiryId,
    Guid? propertyId,
    CancellationToken ct)
  {
    if (enquiryId is null && propertyId is null)
    {
      throw new InvalidOperationException("Link document to an enquiry or property.");
    }

    Enquiry? enquiryForStatus = null;
    if (enquiryId is not null)
    {
      var enquiry = await db.Enquiries
        .Include(e => e.Property)
        .FirstOrDefaultAsync(e => e.Id == enquiryId, ct)
        ?? throw new InvalidOperationException("Enquiry not found.");

      if (role == "tenant" && enquiry.TenantUserId != userId)
      {
        throw new UnauthorizedAccessException();
      }

      if (role == "owner" && enquiry.Property?.OwnerUserId != userId)
      {
        throw new UnauthorizedAccessException();
      }

      propertyId ??= enquiry.PropertyId;
      enquiryForStatus = enquiry;
    }

    if (propertyId is not null && role == "owner")
    {
      var owned = await db.Properties.AsNoTracking()
        .AnyAsync(p => p.Id == propertyId && p.OwnerUserId == userId, ct);
      if (!owned)
      {
        throw new UnauthorizedAccessException();
      }
    }

    if (role is not ("tenant" or "owner" or "admin"))
    {
      throw new UnauthorizedAccessException();
    }

    var entity = new DocumentRecord
    {
      Id = Guid.NewGuid(),
      DocumentType = documentType,
      FileName = fileName,
      StorageKey = storageKey,
      PropertyId = propertyId,
      EnquiryId = enquiryId,
      UploadedByUserId = userId,
      ReviewStatus = DocumentReviewStatuses.Pending,
      CreatedAtUtc = DateTime.UtcNow,
    };
    db.Documents.Add(entity);

    if (role == "tenant" && enquiryForStatus is not null)
    {
      var preDocStatuses = new HashSet<string>(StringComparer.Ordinal)
      {
        "New",
        "Contact Pending",
        "Contacted",
        "Interested",
      };
      if (preDocStatuses.Contains(enquiryForStatus.Status))
      {
        enquiryForStatus.Status = "Documentation Pending";
        enquiryForStatus.StatusUpdatedAtUtc = DateTime.UtcNow;
        await EnquiryListingSync.ApplyEnquiryStatusChangeAsync(db, enquiryForStatus, enquiryForStatus.Status, ct);
      }
    }

    await db.SaveChangesAsync(ct);

    await audit.RecordAsync(
      "Document",
      "Registered",
      $"{documentType} — {fileName}",
      userId,
      null,
      "document",
      entity.Id,
      ct);

    return await db.Documents.AsNoTracking()
      .Include(d => d.UploadedBy)
      .Include(d => d.Property).ThenInclude(p => p!.Building)
      .Include(d => d.Enquiry).ThenInclude(e => e!.Property).ThenInclude(p => p!.Building)
      .FirstAsync(d => d.Id == entity.Id, ct);
  }

  private static bool CanAccess(DocumentRecord d, string role, Guid userId) =>
    role switch
    {
      "admin" => true,
      "tenant" => d.UploadedByUserId == userId || d.Enquiry?.TenantUserId == userId,
      "owner" => d.UploadedByUserId == userId
                 || d.Property?.OwnerUserId == userId
                 || d.Enquiry?.Property?.OwnerUserId == userId,
      _ => false,
    };

  private static string ContentTypeFor(string fileName) =>
    Path.GetExtension(fileName).ToLowerInvariant() switch
    {
      ".pdf" => "application/pdf",
      ".jpg" or ".jpeg" => "image/jpeg",
      ".png" => "image/png",
      ".webp" => "image/webp",
      _ => "application/octet-stream",
    };

  private DocumentDto Map(DocumentRecord d) => Map(d, storage);

  internal static DocumentDto Map(DocumentRecord d, LocalDocumentStorageService storage) =>
    new(
      d.Id,
      d.DocumentType,
      d.FileName,
      d.ReviewStatus,
      d.ReviewRemarks,
      d.PropertyId,
      d.EnquiryId,
      d.UploadedBy?.FullName ?? "—",
      d.UploadedBy?.Role ?? "—",
      ContextLabel(d),
      d.CreatedAtUtc,
      d.ReviewedAtUtc,
      storage.IsStoredBlob(d.StorageKey) && storage.ResolveReadPath(d.StorageKey) is not null);

  private static string? ContextLabel(DocumentRecord d)
  {
    if (d.Enquiry is not null)
    {
      var unit = d.Enquiry.Property?.UnitCode ?? "—";
      return $"Enquiry · {unit}";
    }

    if (d.Property is not null)
    {
      return $"Property · {d.Property.UnitCode}";
    }

    return null;
  }
}