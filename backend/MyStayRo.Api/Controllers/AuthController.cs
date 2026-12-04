using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data;
using MyStayRo.Api.Data.Entities;
using MyStayRo.Api.Dtos;
using MyStayRo.Api.Services;
using System.Security.Claims;

namespace MyStayRo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(
  MyStayRoDbContext db,
  JwtTokenService tokens,
  RegistrationSessionStore registrations,
  PasswordResetSessionStore passwordResets,
  AuditRecorder audit,
  IOptions<AuthOptions> authOptions) : ControllerBase
{
  private readonly AuthOptions _auth = authOptions.Value;

  [HttpPost("login")]
  public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
  {
    var email = request.Email.Trim().ToLowerInvariant();
    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive, ct);
    if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
    {
      await audit.RecordAsync(
        "Security",
        "LoginFailed",
        $"Failed login for {email}",
        actorEmail: email,
        ct: ct);
      return Unauthorized(new { message = "Invalid email or password." });
    }

    await audit.RecordAsync(
      "Security",
      "LoginSuccess",
      $"User signed in ({user.Role})",
      user.Id,
      user.Email,
      ct: ct);

    return Ok(new LoginResponse(tokens.CreateToken(user), user.Id, user.Email, user.FullName, user.Role));
  }

  [HttpPost("register")]
  public ActionResult<RegisterResponse> Register([FromBody] RegisterRequest request)
  {
    var role = request.Role.Trim().ToLowerInvariant();
    if (AccountPolicy.IsInviteOnly(role))
    {
      return BadRequest(new
      {
        message = $"{role} accounts are invitation-only. Contact MyStayRo to request access (D-001 / MYR-003).",
      });
    }

    if (!AccountPolicy.CanSelfRegister(role))
    {
      return BadRequest(new { message = "Invalid role." });
    }

    var email = request.Email.Trim().ToLowerInvariant();
    if (db.Users.Any(u => u.Email == email))
    {
      return Conflict(new { message = "An account with this email already exists." });
    }

    var otp = _auth.CreateOtpCode();
    registrations.Set(new PendingRegistration(
      request.FullName.Trim(),
      email,
      request.Phone.Trim(),
      role,
      otp));

    var hint = _auth.ExposeOtpInResponses && _auth.UseDemoOtp
      ? $"Use OTP {otp}"
      : "Check your email or SMS for the verification code.";
    return Ok(new RegisterResponse(
      _auth.UseDemoOtp
        ? "OTP issued (simulated). No email/SMS sent in dev."
        : "OTP issued. Delivery channel depends on environment configuration.",
      hint));
  }

  [HttpPost("verify-otp")]
  public ActionResult VerifyOtp([FromBody] VerifyOtpRequest request)
  {
    var email = request.Email.Trim().ToLowerInvariant();
    if (!registrations.TryGet(email, out var pending) || pending.OtpCode != request.Code)
    {
      return BadRequest(new { message = "Invalid or expired OTP." });
    }

    return Ok(new { verified = true });
  }

  [HttpPost("activate")]
  public async Task<ActionResult<LoginResponse>> Activate([FromBody] ActivateRequest request, CancellationToken ct)
  {
    var email = request.Email.Trim().ToLowerInvariant();
    if (!registrations.TryGet(email, out var pending))
    {
      return BadRequest(new { message = "No pending registration for this email." });
    }

    if (request.Password.Length < 8)
    {
      return BadRequest(new { message = "Password must be at least 8 characters." });
    }

    var user = new AppUser
    {
      Id = Guid.NewGuid(),
      Email = pending.Email,
      FullName = pending.FullName,
      Phone = pending.Phone,
      Role = pending.Role,
      PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
      IsActive = true,
      CreatedAtUtc = DateTime.UtcNow,
    };
    db.Users.Add(user);
    await db.SaveChangesAsync(ct);
    registrations.Remove(email);

    return Ok(new LoginResponse(tokens.CreateToken(user), user.Id, user.Email, user.FullName, user.Role));
  }

  [HttpPost("forgot-password")]
  public async Task<ActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
  {
    var email = request.Email.Trim().ToLowerInvariant();
    if (await db.Users.AnyAsync(u => u.Email == email && u.IsActive, ct))
    {
      var otp = _auth.CreateOtpCode();
      passwordResets.Set(new PendingPasswordReset(email, otp));
      await audit.RecordAsync(
        "Security",
        "PasswordResetRequested",
        _auth.UseDemoOtp ? "Password reset OTP issued (dev)" : "Password reset OTP issued",
        actorEmail: email,
        ct: ct);
    }

    return Ok(new { message = "If the account exists, a verification code has been sent (simulated)." });
  }

  [HttpPost("verify-reset-otp")]
  public ActionResult VerifyResetOtp([FromBody] VerifyOtpRequest request)
  {
    var email = request.Email.Trim().ToLowerInvariant();
    if (!passwordResets.TryGet(email, out var pending) || pending.OtpCode != request.Code.Trim())
    {
      return BadRequest(new { message = "Invalid or expired OTP." });
    }

    return Ok(new { verified = true });
  }

  [HttpPost("reset-password")]
  public async Task<ActionResult> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
  {
    var email = request.Email.Trim().ToLowerInvariant();
    if (!passwordResets.TryGet(email, out var pending) || pending.OtpCode != request.Code.Trim())
    {
      return BadRequest(new { message = "Invalid or expired OTP." });
    }

    if (request.NewPassword.Length < 8)
    {
      return BadRequest(new { message = "Password must be at least 8 characters." });
    }

    var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email && u.IsActive, ct);
    if (user is null)
    {
      return BadRequest(new { message = "Account not found." });
    }

    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
    await db.SaveChangesAsync(ct);
    passwordResets.Remove(email);

    await audit.RecordAsync(
      "Security",
      "PasswordResetCompleted",
      "Password updated via reset flow",
      user.Id,
      user.Email,
      ct: ct);

    return Ok(new { message = "Password updated. You can sign in." });
  }

  [Authorize]
  [HttpGet("me")]
  public async Task<ActionResult> Me(CancellationToken ct)
  {
    if (!Guid.TryParse(User.FindFirstValue("sub"), out var userId))
    {
      return Unauthorized();
    }

    var user = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == userId, ct);
    return user is null
      ? NotFound()
      : Ok(new { user.Id, user.Email, user.FullName, user.Role, user.Phone });
  }
}