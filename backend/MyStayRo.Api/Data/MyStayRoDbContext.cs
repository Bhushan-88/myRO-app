using Microsoft.EntityFrameworkCore;
using MyStayRo.Api.Data.Entities;

namespace MyStayRo.Api.Data;

public class MyStayRoDbContext(DbContextOptions<MyStayRoDbContext> options) : DbContext(options)
{
  public DbSet<AppUser> Users => Set<AppUser>();
  public DbSet<Project> Projects => Set<Project>();
  public DbSet<Building> Buildings => Set<Building>();
  public DbSet<PropertyUnit> Properties => Set<PropertyUnit>();
  public DbSet<Enquiry> Enquiries => Set<Enquiry>();
  public DbSet<OwnerConsent> OwnerConsents => Set<OwnerConsent>();
  public DbSet<RentBand> RentBands => Set<RentBand>();
  public DbSet<DocumentRecord> Documents => Set<DocumentRecord>();
  public DbSet<Tenancy> Tenancies => Set<Tenancy>();
  public DbSet<ServiceTicket> ServiceTickets => Set<ServiceTicket>();
  public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<AppUser>(e =>
    {
      e.HasIndex(x => x.Email).IsUnique();
      e.Property(x => x.Email).HasMaxLength(256);
      e.Property(x => x.Role).HasMaxLength(32);
    });

    modelBuilder.Entity<Project>(e => e.Property(x => x.Name).HasMaxLength(200));
    modelBuilder.Entity<Building>(e => e.Property(x => x.Name).HasMaxLength(120));
    modelBuilder.Entity<PropertyUnit>(e =>
    {
      e.Property(x => x.ListingStatus).HasMaxLength(64);
      e.HasOne(x => x.Project).WithMany(p => p.Properties).OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<Enquiry>(e =>
    {
      e.Property(x => x.Status).HasMaxLength(64);
      e.Property(x => x.AdminRemarks).HasMaxLength(2000);
      e.Property(x => x.PoliceVerificationStatus).HasMaxLength(32);
      e.HasOne(x => x.Property).WithMany().OnDelete(DeleteBehavior.Restrict);
      e.HasOne(x => x.AssignedAdmin).WithMany().OnDelete(DeleteBehavior.SetNull);
    });

    modelBuilder.Entity<RentBand>(e =>
    {
      e.Property(x => x.Label).HasMaxLength(120);
      e.Property(x => x.UnitType).HasMaxLength(32);
      e.Property(x => x.Furnishing).HasMaxLength(64);
      e.HasOne(x => x.Project).WithMany().OnDelete(DeleteBehavior.Cascade);
    });

    modelBuilder.Entity<OwnerConsent>(e =>
    {
      e.Property(x => x.Status).HasMaxLength(32);
      e.Property(x => x.ConsentVersion).HasMaxLength(16);
      e.HasIndex(x => x.OwnerUserId);
      e.HasOne(x => x.Owner).WithMany().OnDelete(DeleteBehavior.Restrict);
    });

    modelBuilder.Entity<AuditEvent>(e =>
    {
      e.Property(x => x.Category).HasMaxLength(64);
      e.Property(x => x.Action).HasMaxLength(64);
      e.Property(x => x.Summary).HasMaxLength(2000);
      e.Property(x => x.ActorEmail).HasMaxLength(256);
      e.Property(x => x.EntityType).HasMaxLength(64);
      e.HasIndex(x => x.OccurredAtUtc);
    });

    modelBuilder.Entity<ServiceTicket>(e =>
    {
      e.Property(x => x.RaisedByRole).HasMaxLength(32);
      e.Property(x => x.Category).HasMaxLength(64);
      e.Property(x => x.Subject).HasMaxLength(200);
      e.Property(x => x.Status).HasMaxLength(32);
      e.Property(x => x.AdminRemarks).HasMaxLength(2000);
      e.HasOne(x => x.Property).WithMany().OnDelete(DeleteBehavior.SetNull);
      e.HasOne(x => x.Tenancy).WithMany().OnDelete(DeleteBehavior.SetNull);
      e.HasOne(x => x.RaisedBy).WithMany().OnDelete(DeleteBehavior.Restrict);
      e.HasOne(x => x.AssignedAdmin).WithMany().OnDelete(DeleteBehavior.SetNull);
    });

    modelBuilder.Entity<Tenancy>(e =>
    {
      e.Property(x => x.Status).HasMaxLength(32);
      e.Property(x => x.AgreementStatus).HasMaxLength(32);
      e.Property(x => x.RenewalOutcome).HasMaxLength(32);
      e.Property(x => x.RenewalNotes).HasMaxLength(2000);
      e.HasIndex(x => x.EnquiryId).IsUnique().HasFilter("[EnquiryId] IS NOT NULL");
      e.HasOne(x => x.Property).WithMany().OnDelete(DeleteBehavior.Restrict);
      e.HasOne(x => x.Enquiry).WithMany().OnDelete(DeleteBehavior.SetNull);
      e.HasOne(x => x.Tenant).WithMany().OnDelete(DeleteBehavior.Restrict);
      e.HasOne(x => x.Owner).WithMany().OnDelete(DeleteBehavior.SetNull);
    });

    modelBuilder.Entity<DocumentRecord>(e =>
    {
      e.Property(x => x.DocumentType).HasMaxLength(64);
      e.Property(x => x.FileName).HasMaxLength(260);
      e.Property(x => x.StorageKey).HasMaxLength(512);
      e.Property(x => x.ReviewStatus).HasMaxLength(32);
      e.Property(x => x.ReviewRemarks).HasMaxLength(2000);
      e.HasOne(x => x.Property).WithMany().OnDelete(DeleteBehavior.Restrict);
      e.HasOne(x => x.Enquiry).WithMany().OnDelete(DeleteBehavior.Restrict);
      e.HasOne(x => x.UploadedBy).WithMany().OnDelete(DeleteBehavior.Restrict);
    });
  }
}