using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Configuration;
using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Data;

public static class DbSeeder
{
  public static async Task SeedAsync(MyStayRoDbContext db, ILogger logger, CancellationToken ct = default)
  {
    if (db.Database.IsRelational())
    {
      await db.Database.MigrateAsync(ct);
    }
    else
    {
      await db.Database.EnsureCreatedAsync(ct);
    }
    await EnsureDemoOwnerConsentAsync(db, ct);
    await EnsureDemoRentBandsAsync(db, ct);
    await EnsureDemoDocumentsAsync(db, ct);
    await EnsureDemoEnquiryPoliceStatusAsync(db, ct);
    await EnsureDemoServiceTicketsAsync(db, ct);
    await EnsureDemoActiveTenancyAsync(db, ct);
    await EnsureDemoRenewalMilestonesAsync(db, ct);

    if (await db.Users.AnyAsync(ct))
    {
      return;
    }

    logger.LogInformation("Seeding MyStayRo database...");

    var users = new[]
    {
      CreateUser("admin@mystayro.com", "Priya Nair", "admin", "Demo@123"),
      CreateUser("owner@demo.com", "Vikram Kulkarni", "owner", "Demo@123"),
      CreateUser("owner2@demo.com", "Sneha Patil", "owner", "Demo@123"),
      CreateUser("tenant@demo.com", "Anita Deshmukh", "tenant", "Demo@123"),
      CreateUser("vtp@demo.com", "BuildCorp VTP", "vtp", "Demo@123"),
      CreateUser("society@demo.com", "Green Valley CHS", "society", "Demo@123"),
    };
    db.Users.AddRange(users);
    await db.SaveChangesAsync(ct);

    var owner = users.First(u => u.Email == "owner@demo.com");
    var owner2 = users.First(u => u.Email == "owner2@demo.com");
    var tenant = users.First(u => u.Role == "tenant");

    var gvr = new Project
    {
      Id = Guid.NewGuid(),
      Name = "Green Valley Residency",
      City = "Pune",
      SocietyFormed = true,
      SocietyFormedEffectiveDate = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc),
    };
    var skyline = new Project
    {
      Id = Guid.NewGuid(),
      Name = "Skyline Heights",
      City = "Mumbai",
      SocietyFormed = false,
    };
    db.Projects.AddRange(gvr, skyline);

    var towerA = new Building { Id = Guid.NewGuid(), ProjectId = gvr.Id, Name = "Tower A" };
    var towerB = new Building { Id = Guid.NewGuid(), ProjectId = gvr.Id, Name = "Tower B" };
    var wing1 = new Building { Id = Guid.NewGuid(), ProjectId = skyline.Id, Name = "Wing 1" };
    db.Buildings.AddRange(towerA, towerB, wing1);

    db.RentBands.AddRange(
      new RentBand
      {
        Id = Guid.NewGuid(),
        ProjectId = gvr.Id,
        Label = "2 BHK semi-furnished",
        UnitType = "2 BHK",
        Furnishing = "Semi-furnished",
        MinSizeSqFt = 900,
        MaxSizeSqFt = 1100,
        MinRent = 22000,
        MaxRent = 28000,
        UpdatedAtUtc = DateTime.UtcNow,
      },
      new RentBand
      {
        Id = Guid.NewGuid(),
        ProjectId = gvr.Id,
        Label = "3 BHK fully furnished",
        UnitType = "3 BHK",
        Furnishing = "Fully furnished",
        MinRent = 28000,
        MaxRent = 38000,
        UpdatedAtUtc = DateTime.UtcNow,
      },
      new RentBand
      {
        Id = Guid.NewGuid(),
        ProjectId = skyline.Id,
        Label = "1 BHK unfurnished",
        UnitType = "1 BHK",
        Furnishing = "Unfurnished",
        MinRent = 15000,
        MaxRent = 22000,
        UpdatedAtUtc = DateTime.UtcNow,
      });

    var properties = new[]
    {
      new PropertyUnit
      {
        Id = Guid.NewGuid(),
        ProjectId = gvr.Id,
        BuildingId = towerA.Id,
        OwnerUserId = owner.Id,
        UnitCode = "A-1204",
        UnitType = "2 BHK",
        SizeSqFt = 980,
        Furnishing = "Semi-furnished",
        ProposedRent = 25000,
        ListingStatus = "Available",
        UpdatedAtUtc = DateTime.UtcNow,
      },
      new PropertyUnit
      {
        Id = Guid.NewGuid(),
        ProjectId = gvr.Id,
        BuildingId = towerB.Id,
        OwnerUserId = owner.Id,
        UnitCode = "B-805",
        UnitType = "3 BHK",
        SizeSqFt = 1250,
        Furnishing = "Fully furnished",
        ProposedRent = 32000,
        ListingStatus = "Pending Verification",
        UpdatedAtUtc = DateTime.UtcNow,
      },
      new PropertyUnit
      {
        Id = Guid.NewGuid(),
        ProjectId = skyline.Id,
        BuildingId = wing1.Id,
        UnitCode = "W1-502",
        UnitType = "1 BHK",
        SizeSqFt = 620,
        Furnishing = "Unfurnished",
        ProposedRent = 18000,
        ListingStatus = "Available",
        UpdatedAtUtc = DateTime.UtcNow,
      },
    };
    db.Properties.AddRange(properties);

    db.Enquiries.AddRange(
      new Enquiry
      {
        Id = Guid.NewGuid(),
        PropertyId = properties[0].Id,
        TenantUserId = tenant.Id,
        TenantDisplayName = tenant.FullName,
        Status = "New",
        Message = "Interested in scheduling a visit.",
        CreatedAtUtc = DateTime.UtcNow.AddDays(-2),
      },
      new Enquiry
      {
        Id = Guid.NewGuid(),
        PropertyId = properties[2].Id,
        TenantUserId = tenant.Id,
        TenantDisplayName = tenant.FullName,
        Status = "Documentation Pending",
        PoliceVerificationStatus = PoliceVerificationStatuses.Pending,
        CreatedAtUtc = DateTime.UtcNow.AddDays(-5),
      });

    var now = DateTime.UtcNow;
    db.OwnerConsents.AddRange(
      CreateConsent(owner.Id, "Active", now.AddMonths(-2)),
      CreateConsent(owner2.Id, "Pending", null));

    properties[0].ListingStatus = "Occupied";
    db.Tenancies.Add(new Tenancy
    {
      Id = Guid.NewGuid(),
      PropertyId = properties[0].Id,
      TenantUserId = tenant.Id,
      OwnerUserId = owner.Id,
      AgreedRent = properties[0].ProposedRent,
      StartDateUtc = now.AddMonths(-6),
      EndDateUtc = now.AddDays(58),
      Status = TenancyStatuses.Active,
      AgreementStatus = "Signed",
      RenewalOutcome = RenewalOutcomes.Pending,
      CreatedAtUtc = now.AddMonths(-6),
      UpdatedAtUtc = now,
    });

    await db.SaveChangesAsync(ct);
    logger.LogInformation("Seed complete.");
  }

  /// <summary>Backfill active lease for demos when DB was seeded before MYR-335 walkthrough data.</summary>
  private static async Task EnsureDemoActiveTenancyAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    if (await db.Tenancies.AnyAsync(t => t.Status == TenancyStatuses.Active, ct))
    {
      return;
    }

    var tenant = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == "tenant@demo.com", ct);
    var owner = await db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Email == "owner@demo.com", ct);
    var property = await db.Properties.FirstOrDefaultAsync(p => p.UnitCode == "A-1204", ct);
    if (tenant is null || owner is null || property is null)
    {
      return;
    }

    var now = DateTime.UtcNow;
    property.ListingStatus = "Occupied";
    property.UpdatedAtUtc = now;
    db.Tenancies.Add(new Tenancy
    {
      Id = Guid.NewGuid(),
      PropertyId = property.Id,
      TenantUserId = tenant.Id,
      OwnerUserId = owner.Id,
      AgreedRent = property.ProposedRent,
      StartDateUtc = now.AddMonths(-6),
      EndDateUtc = now.AddDays(58),
      Status = TenancyStatuses.Active,
      AgreementStatus = "Signed",
      RenewalOutcome = RenewalOutcomes.Pending,
      CreatedAtUtc = now.AddMonths(-6),
      UpdatedAtUtc = now,
    });
    await db.SaveChangesAsync(ct);
  }

  private static async Task EnsureDemoRenewalMilestonesAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    var tenancy = await db.Tenancies
      .Include(t => t.Property)
      .Where(t => t.Status == TenancyStatuses.Active)
      .OrderBy(t => t.EndDateUtc)
      .FirstOrDefaultAsync(ct);

    if (tenancy is null)
    {
      return;
    }

    var targetEnd = DateTime.UtcNow.Date.AddDays(58);
    if (tenancy.EndDateUtc.Date > targetEnd.AddDays(10))
    {
      tenancy.EndDateUtc = targetEnd;
      tenancy.RenewalOutcome ??= RenewalOutcomes.Pending;
      tenancy.UpdatedAtUtc = DateTime.UtcNow;
      await db.SaveChangesAsync(ct);
    }
  }

  private static async Task EnsureDemoServiceTicketsAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    if (await db.ServiceTickets.AnyAsync(ct))
    {
      return;
    }

    var tenant = await db.Users.FirstOrDefaultAsync(u => u.Email == "tenant@demo.com", ct);
    var owner = await db.Users.FirstOrDefaultAsync(u => u.Email == "owner@demo.com", ct);
    var admin = await db.Users.FirstOrDefaultAsync(u => u.Email == "admin@mystayro.com", ct);
    var property = await db.Properties.AsNoTracking().FirstOrDefaultAsync(p => p.UnitCode == "A-1204", ct);
    if (tenant is null || owner is null || property is null)
    {
      return;
    }

    var now = DateTime.UtcNow;
    db.ServiceTickets.AddRange(
      new ServiceTicket
      {
        Id = Guid.NewGuid(),
        PropertyId = property.Id,
        RaisedByUserId = tenant.Id,
        RaisedByRole = "tenant",
        Category = ServiceTicketCategories.Maintenance,
        Subject = "AC not cooling in bedroom",
        Description = "Issue started two days ago.",
        Status = ServiceTicketStatuses.Open,
        CreatedAtUtc = now.AddHours(-5),
        UpdatedAtUtc = now.AddHours(-5),
      },
      new ServiceTicket
      {
        Id = Guid.NewGuid(),
        PropertyId = property.Id,
        RaisedByUserId = owner.Id,
        RaisedByRole = "owner",
        Category = ServiceTicketCategories.Access,
        Subject = "Duplicate key request",
        Status = ServiceTicketStatuses.InProgress,
        AssignedAdminUserId = admin?.Id,
        AdminRemarks = "Coordinate with society security.",
        CreatedAtUtc = now.AddDays(-1),
        UpdatedAtUtc = now.AddHours(-2),
      });
    await db.SaveChangesAsync(ct);
  }

  private static async Task EnsureDemoEnquiryPoliceStatusAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    var enquiry = await db.Enquiries.FirstOrDefaultAsync(e => e.Status == "Documentation Pending", ct);
    if (enquiry is null || enquiry.PoliceVerificationStatus is not null)
    {
      return;
    }

    enquiry.PoliceVerificationStatus = PoliceVerificationStatuses.Pending;
    await db.SaveChangesAsync(ct);
  }

  private static async Task EnsureDemoDocumentsAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    if (await db.Documents.AnyAsync(ct))
    {
      return;
    }

    var enquiry = await db.Enquiries
      .Include(e => e.Property)
      .OrderByDescending(e => e.CreatedAtUtc)
      .FirstOrDefaultAsync(ct);
    var tenant = await db.Users.FirstOrDefaultAsync(u => u.Email == "tenant@demo.com", ct);
    if (enquiry is null || tenant is null)
    {
      return;
    }

    db.Documents.Add(
      new DocumentRecord
      {
        Id = Guid.NewGuid(),
        DocumentType = "ID Proof",
        FileName = "aadhaar-scan.pdf",
        StorageKey = $"simulated/{tenant.Id:N}/aadhaar-scan.pdf",
        EnquiryId = enquiry.Id,
        PropertyId = enquiry.PropertyId,
        UploadedByUserId = tenant.Id,
        ReviewStatus = DocumentReviewStatuses.Pending,
        CreatedAtUtc = DateTime.UtcNow.AddHours(-3),
      });
    await db.SaveChangesAsync(ct);
  }

  private static async Task EnsureDemoRentBandsAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    if (await db.RentBands.AnyAsync(ct))
    {
      return;
    }

    var gvr = await db.Projects.FirstOrDefaultAsync(p => p.Name == "Green Valley Residency", ct);
    var skyline = await db.Projects.FirstOrDefaultAsync(p => p.Name == "Skyline Heights", ct);
    if (gvr is null || skyline is null)
    {
      return;
    }

    var now = DateTime.UtcNow;
    db.RentBands.AddRange(
      new RentBand
      {
        Id = Guid.NewGuid(),
        ProjectId = gvr.Id,
        Label = "2 BHK semi-furnished",
        UnitType = "2 BHK",
        Furnishing = "Semi-furnished",
        MinSizeSqFt = 900,
        MaxSizeSqFt = 1100,
        MinRent = 22000,
        MaxRent = 28000,
        UpdatedAtUtc = now,
      },
      new RentBand
      {
        Id = Guid.NewGuid(),
        ProjectId = gvr.Id,
        Label = "3 BHK fully furnished",
        UnitType = "3 BHK",
        Furnishing = "Fully furnished",
        MinRent = 28000,
        MaxRent = 38000,
        UpdatedAtUtc = now,
      },
      new RentBand
      {
        Id = Guid.NewGuid(),
        ProjectId = skyline.Id,
        Label = "1 BHK unfurnished",
        UnitType = "1 BHK",
        Furnishing = "Unfurnished",
        MinRent = 15000,
        MaxRent = 22000,
        UpdatedAtUtc = now,
      });
    await db.SaveChangesAsync(ct);
  }

  private static async Task EnsureDemoOwnerConsentAsync(MyStayRoDbContext db, CancellationToken ct)
  {
    if (await db.OwnerConsents.AnyAsync(ct))
    {
      return;
    }

    var owner = await db.Users.FirstOrDefaultAsync(u => u.Email == "owner@demo.com", ct);
    if (owner is null)
    {
      return;
    }

    db.OwnerConsents.Add(CreateConsent(owner.Id, "Active", DateTime.UtcNow.AddMonths(-2)));
    await db.SaveChangesAsync(ct);
  }

  private static OwnerConsent CreateConsent(Guid ownerId, string status, DateTime? consentedAt) => new()
  {
    Id = Guid.NewGuid(),
    OwnerUserId = ownerId,
    Status = status,
    ConsentVersion = ConsentPolicy.CurrentVersion,
    Purpose = ConsentPolicy.Purpose,
    ConsentTextSnapshot = ConsentPolicy.ConsentText,
    ConsentedAtUtc = consentedAt,
    CreatedAtUtc = DateTime.UtcNow,
    UpdatedAtUtc = DateTime.UtcNow,
  };

  private static AppUser CreateUser(string email, string name, string role, string password) => new()
  {
    Id = Guid.NewGuid(),
    Email = email.ToLowerInvariant(),
    FullName = name,
    Role = role,
    PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
    IsActive = true,
    CreatedAtUtc = DateTime.UtcNow,
  };
}