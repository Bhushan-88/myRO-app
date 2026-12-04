using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Dtos;

namespace MyStayRo.Api.Tests;

/// <summary>MYR-507–509 — API lifecycle smoke via in-memory host.</summary>
public class ApiIntegrationTests : IClassFixture<MyStayRoWebApplicationFactory>
{
  private readonly HttpClient _client;
  private static readonly JsonSerializerOptions Json = new() { PropertyNameCaseInsensitive = true };

  public ApiIntegrationTests(MyStayRoWebApplicationFactory factory)
  {
    _client = factory.CreateClient();
  }

  [Fact]
  public async Task DocumentUpload_TenantCanUploadAndDownload()
  {
    var token = await LoginAsync("tenant@demo.com", "Demo@123");
    var enquiries = await GetAsync<List<EnquiryDto>>("/api/enquiries", token);
    Assert.NotEmpty(enquiries);
    var enquiry = enquiries[0];

    using var form = new MultipartFormDataContent();
    var file = new ByteArrayContent(Encoding.UTF8.GetBytes("%PDF-1.4 test"));
    file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
    form.Add(file, "file", "id-proof.pdf");
    form.Add(new StringContent("ID Proof"), "documentType");
    form.Add(new StringContent(enquiry.Id.ToString()), "enquiryId");

    using var upload = await SendAsync(HttpMethod.Post, "/api/documents/upload", token, form);
    Assert.Equal(HttpStatusCode.OK, upload.StatusCode);
    var doc = await Deserialize<DocumentDto>(upload);
    Assert.NotEqual(Guid.Empty, doc.Id);

    using var download = await SendAsync(HttpMethod.Get, $"/api/documents/{doc.Id}/content", token);
    Assert.Equal(HttpStatusCode.OK, download.StatusCode);
    Assert.True(download.Content.Headers.ContentLength > 0);
  }

  [Fact]
  public async Task PoliceVerification_AdminCanUpdateStatus()
  {
    var token = await LoginAsync("admin@mystayro.com", "Demo@123");
    var enquiries = await GetAsync<List<EnquiryDto>>("/api/enquiries", token);
    var target = enquiries.FirstOrDefault(e => e.Status is "Documentation Pending" or "Agreement in Progress")
                 ?? enquiries[0];

    var body = new UpdateEnquiryStatusRequest(
      target.Status,
      null,
      null,
      PoliceVerificationStatuses.Completed);

    using var response = await SendAsync(
      HttpMethod.Patch,
      $"/api/enquiries/{target.Id}",
      token,
      JsonContent.Create(body));

    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    var updated = await Deserialize<EnquiryDetailDto>(response);
    Assert.Equal(PoliceVerificationStatuses.Completed, updated.PoliceVerificationStatus);
  }

  [Fact]
  public async Task OperationalReport_AdminReturnsOk()
  {
    var token = await LoginAsync("admin@mystayro.com", "Demo@123");
    using var response = await SendAsync(HttpMethod.Get, "/api/reports/operational", token);
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }

  [Fact]
  public async Task TenancyAndTicket_TenantCreates_AdminResolves()
  {
    var tenantToken = await LoginAsync("tenant@demo.com", "Demo@123");
    var adminToken = await LoginAsync("admin@mystayro.com", "Demo@123");

    var tenancies = await GetAsync<List<TenancyDto>>("/api/tenancies", adminToken);
    Assert.Contains(tenancies, t => t.Status == TenancyStatuses.Active);

    var create = new CreateServiceTicketRequest(
      null,
      null,
      ServiceTicketCategories.Maintenance,
      "Integration test ticket",
      "Leaking tap in kitchen");

    using var createResponse = await SendAsync(
      HttpMethod.Post,
      "/api/servicetickets",
      tenantToken,
      JsonContent.Create(create));
    Assert.Equal(HttpStatusCode.OK, createResponse.StatusCode);
    var ticket = await Deserialize<ServiceTicketDto>(createResponse);

    var patch = new { status = ServiceTicketStatuses.Resolved, adminRemarks = "Fixed via integration test" };
    using var patchResponse = await SendAsync(
      HttpMethod.Patch,
      $"/api/admin/service-tickets/{ticket.Id}",
      adminToken,
      JsonContent.Create(patch));
    Assert.Equal(HttpStatusCode.OK, patchResponse.StatusCode);
    var updated = await Deserialize<ServiceTicketDto>(patchResponse);
    Assert.Equal(ServiceTicketStatuses.Resolved, updated.Status);
  }

  private async Task<string> LoginAsync(string email, string password)
  {
    using var response = await _client.PostAsJsonAsync("/api/auth/login", new { email, password });
    response.EnsureSuccessStatusCode();
    var login = await Deserialize<LoginResponse>(response);
    return login.Token;
  }

  private async Task<T> GetAsync<T>(string path, string token)
  {
    using var response = await SendAsync(HttpMethod.Get, path, token);
    response.EnsureSuccessStatusCode();
    return await Deserialize<T>(response);
  }

  private Task<HttpResponseMessage> SendAsync(HttpMethod method, string path, string token, HttpContent? content = null)
  {
    var request = new HttpRequestMessage(method, path);
    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
    if (content is not null)
    {
      request.Content = content;
    }

    return _client.SendAsync(request);
  }

  private static async Task<T> Deserialize<T>(HttpResponseMessage response)
  {
    var json = await response.Content.ReadAsStringAsync();
    return JsonSerializer.Deserialize<T>(json, Json)!;
  }
}