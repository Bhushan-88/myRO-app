namespace MyStayRo.Api.Services;

/// <summary>MYR-315 — dev-local blob store (replace with Azure Blob in production).</summary>
public class LocalDocumentStorageService(IWebHostEnvironment env, IConfiguration configuration)
{
  private static readonly string[] AllowedExtensions = [".pdf", ".jpg", ".jpeg", ".png", ".webp"];

  private string RootPath =>
    Path.GetFullPath(
      Path.Combine(
        env.ContentRootPath,
        configuration["DocumentStorage:Path"] ?? "App_Data/document-uploads"));

  public long MaxBytes =>
    long.TryParse(configuration["DocumentStorage:MaxBytes"], out var b) ? b : 10 * 1024 * 1024;

  public bool IsStoredBlob(string storageKey) =>
    !string.IsNullOrWhiteSpace(storageKey)
    && !storageKey.StartsWith("simulated/", StringComparison.OrdinalIgnoreCase);

  public void ValidateFile(IFormFile file)
  {
    if (file.Length == 0)
    {
      throw new InvalidOperationException("Empty file.");
    }

    if (file.Length > MaxBytes)
    {
      throw new InvalidOperationException($"File exceeds {MaxBytes / (1024 * 1024)} MB limit.");
    }

    var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
    if (!AllowedExtensions.Contains(ext, StringComparer.Ordinal))
    {
      throw new InvalidOperationException("Allowed types: PDF, JPG, PNG, WEBP.");
    }
  }

  public async Task<string> SaveAsync(IFormFile file, Guid userId, CancellationToken ct)
  {
    ValidateFile(file);
    var safeName = SanitizeFileName(file.FileName);
    var key = $"{userId:N}/{Guid.NewGuid():N}_{safeName}";
    var fullPath = ResolveWritablePath(key);
    Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
    await using var stream = File.Create(fullPath);
    await file.CopyToAsync(stream, ct);
    return key.Replace('\\', '/');
  }

  public string? ResolveReadPath(string storageKey)
  {
    if (!IsStoredBlob(storageKey))
    {
      return null;
    }

    var fullPath = Path.GetFullPath(Path.Combine(RootPath, storageKey.Replace('/', Path.DirectorySeparatorChar)));
    var root = Path.GetFullPath(RootPath);
    if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath))
    {
      return null;
    }

    return fullPath;
  }

  private string ResolveWritablePath(string storageKey)
  {
    var fullPath = Path.GetFullPath(Path.Combine(RootPath, storageKey.Replace('/', Path.DirectorySeparatorChar)));
    var root = Path.GetFullPath(RootPath);
    if (!fullPath.StartsWith(root, StringComparison.OrdinalIgnoreCase))
    {
      throw new InvalidOperationException("Invalid storage key.");
    }

    return fullPath;
  }

  public static string SanitizeFileName(string name) =>
    string.Join('_', name.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
}