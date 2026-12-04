using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/admin/documents")]
[Authorize(Roles = "admin")]
public class AdminDocumentsController(MyStayRoDbContext db, LocalDocumentStorageService storage) : ControllerBase
{
  [HttpGet("review-queue")]
  public async Task<ActionResult<IReadOnlyList<DocumentDto>>> ReviewQueue(CancellationToken ct)
  {
    var list = await db.Documents.AsNoTracking()
      .Include(d => d.UploadedBy)
      .Include(d => d.Property).ThenInclude(p => p!.Building)
      .Include(d => d.Enquiry).ThenInclude(e => e!.Property).ThenInclude(p => p!.Building)
      .Where(d => d.ReviewStatus == DocumentReviewStatuses.Pending)
      .OrderBy(d => d.CreatedAtUtc)
      .ToListAsync(ct);

    return Ok(list.Select(d => DocumentsController.Map(d, storage)).ToList());
  }

  [HttpPost("{id:guid}/review")]
  public async Task<ActionResult<DocumentDto>> Review(Guid id, [FromBody] DocumentReviewRequest body, CancellationToken ct)
  {
    var decision = body.Decision.Trim().ToLowerInvariant();
    var status = decision switch
    {
      "approve" => DocumentReviewStatuses.Approved,
      "reject" => DocumentReviewStatuses.Rejected,
      _ => null,
    };

    if (status is null)
    {
      return BadRequest(new { message = "Decision must be approve or reject." });
    }

    if (status == DocumentReviewStatuses.Rejected && string.IsNullOrWhiteSpace(body.Remarks))
    {
      return BadRequest(new { message = "Remarks are required when rejecting." });
    }

    var doc = await db.Documents
      .Include(d => d.UploadedBy)
      .Include(d => d.Property).ThenInclude(p => p!.Building)
      .Include(d => d.Enquiry).ThenInclude(e => e!.Property).ThenInclude(p => p!.Building)
      .FirstOrDefaultAsync(d => d.Id == id, ct);

    if (doc is null)
    {
      return NotFound();
    }

    doc.ReviewStatus = status;
    doc.ReviewRemarks = string.IsNullOrWhiteSpace(body.Remarks) ? null : body.Remarks.Trim();
    doc.ReviewedAtUtc = DateTime.UtcNow;
    await db.SaveChangesAsync(ct);

    return Ok(DocumentsController.Map(doc, storage));
  }
}