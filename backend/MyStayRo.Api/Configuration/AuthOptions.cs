namespace MyStayRo.Api.Configuration;

/// <summary>MYR-602 — dev/demo OTP vs production (no leaked codes).</summary>
public class AuthOptions
{
  public const string SectionName = "Auth";

  public bool UseDemoOtp { get; init; }
  public string DemoOtpCode { get; init; } = "123456";
  public bool ExposeOtpInResponses { get; init; }

  public string CreateOtpCode() =>
    UseDemoOtp && !string.IsNullOrWhiteSpace(DemoOtpCode)
      ? DemoOtpCode.Trim()
      : Random.Shared.Next(100000, 999999).ToString();
}