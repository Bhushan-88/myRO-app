using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.FileProviders;
using Moq;
using MyStayRo.Api.Services;

namespace MyStayRo.Api.Tests;

/// <summary>MYR-507 — upload validation rules.</summary>
public class LocalDocumentStorageServiceTests : IDisposable
{
  private readonly string _tempRoot;
  private readonly LocalDocumentStorageService _storage;

  public LocalDocumentStorageServiceTests()
  {
    _tempRoot = Path.Combine(Path.GetTempPath(), "mystayro-test-" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(_tempRoot);

    var env = new Mock<IWebHostEnvironment>();
    env.Setup(e => e.ContentRootPath).Returns(_tempRoot);

    var config = new ConfigurationBuilder()
      .AddInMemoryCollection(new Dictionary<string, string?> { ["DocumentStorage:MaxBytes"] = "1024" })
      .Build();

    _storage = new LocalDocumentStorageService(env.Object, config);
  }

  [Fact]
  public void RejectsDisallowedExtension()
  {
    var file = FormFile("malware.exe", 10);
    Assert.Throws<InvalidOperationException>(() => _storage.ValidateFile(file));
  }

  [Fact]
  public void RejectsOversizedFile()
  {
    var file = FormFile("doc.pdf", 2048);
    Assert.Throws<InvalidOperationException>(() => _storage.ValidateFile(file));
  }

  public void Dispose()
  {
    try
    {
      Directory.Delete(_tempRoot, true);
    }
    catch
    {
      // ignored
    }
  }

  private static IFormFile FormFile(string name, long length)
  {
    var stream = new MemoryStream(new byte[length]);
    return new FormFile(stream, 0, length, "file", name);
  }
}