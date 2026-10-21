using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Api.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    { }

    public DbSet<Specialty> Specialties => Set<Specialty>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<ProblemType> ProblemTypes => Set<ProblemType>();
    public DbSet<UserSpecialty> UserSpecialties => Set<UserSpecialty>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ReportTechnician> ReportTechnicians => Set<ReportTechnician>();
    public DbSet<ReportHistory> ReportHistories => Set<ReportHistory>();
    public DbSet<ReportPhoto> ReportPhotos => Set<ReportPhoto>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        ConfigureSpecialty(builder);
        ConfigureLocation(builder);
        ConfigureProblemType(builder);
        ConfigureUserSpecialty(builder);
        ConfigureReport(builder);
        ConfigureReportTechnician(builder);
        ConfigureReportHistory(builder);
        ConfigureReportPhoto(builder);
        ConfigureNotification(builder);

        SeedData(builder);
    }

    private static void SeedData(ModelBuilder builder)
    {
        builder.Entity<Specialty>().HasData(DomainSeedData.Specialties);
        builder.Entity<ProblemType>().HasData(DomainSeedData.ProblemTypes);
        builder.Entity<Location>().HasData(DomainSeedData.Locations);
    }

    private static void ConfigureSpecialty(ModelBuilder builder)
    {
        builder.Entity<Specialty>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(100);
            e.Property(x => x.Description).HasMaxLength(500);

            e.HasIndex(x => x.Name).IsUnique();
        });
    }

    private static void ConfigureLocation(ModelBuilder builder)
    {
        builder.Entity<Location>(e =>
        {
            e.Property(x => x.Latitude).HasPrecision(9, 6);
            e.Property(x => x.Longitude).HasPrecision(9, 6);
            e.Property(x => x.PhotoUrl).HasMaxLength(500);
            e.Property(x => x.Description).HasMaxLength(500);
        });
    }

    private static void ConfigureProblemType(ModelBuilder builder)
    {
        builder.Entity<ProblemType>(e =>
        {
            e.Property(x => x.Name).IsRequired().HasMaxLength(150);
            e.Property(x => x.Description).HasMaxLength(500);

            e.HasOne(x => x.Specialty)
                .WithMany(s => s.ProblemTypes)
                .HasForeignKey(x => x.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureUserSpecialty(ModelBuilder builder)
    {
        builder.Entity<UserSpecialty>(e =>
        {
            e.HasKey(x => new { x.UserId, x.SpecialtyId });

            e.HasOne(x => x.Specialty)
                .WithMany(s => s.UserSpecialties)
                .HasForeignKey(x => x.SpecialtyId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureReport(ModelBuilder builder)
    {
        builder.Entity<Report>(e =>
        {
            e.Property(x => x.TicketNumber).UseIdentityColumn();
            e.HasIndex(x => x.TicketNumber).IsUnique();

            e.Property(x => x.Description).IsRequired().HasMaxLength(2000);

            e.HasIndex(x => x.Status);
            e.HasIndex(x => x.ReporterId);

            e.HasOne(x => x.Location)
                .WithMany(l => l.Reports)
                .HasForeignKey(x => x.LocationId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.ProblemType)
                .WithMany()
                .HasForeignKey(x => x.ProblemTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Specialty)
                .WithMany()
                .HasForeignKey(x => x.SpecialtyId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.ReporterId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.CancelledBy)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureReportTechnician(ModelBuilder builder)
    {
        builder.Entity<ReportTechnician>(e =>
        {
            e.HasKey(x => new { x.ReportId, x.UserId });

            e.HasOne(x => x.Report)
                .WithMany(r => r.ReportTechnicians)
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureReportHistory(ModelBuilder builder)
    {
        builder.Entity<ReportHistory>(e =>
        {
            e.Property(x => x.CommentText).HasMaxLength(1000);

            e.HasOne(x => x.Report)
                .WithMany(r => r.ReportHistories)
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.PreviousTechnicianId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.NewTechnicianId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigureReportPhoto(ModelBuilder builder)
    {
        builder.Entity<ReportPhoto>(e =>
        {
            e.Property(x => x.Url).IsRequired().HasMaxLength(500);

            e.HasOne(x => x.Report)
                .WithMany(r => r.ReportPhotos)
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    private static void ConfigureNotification(ModelBuilder builder)
    {
        builder.Entity<Notification>(e =>
        {
            e.Property(x => x.Message).IsRequired().HasMaxLength(500);

            e.HasIndex(x => new { x.UserId, x.Read });

            e.HasOne(x => x.Report)
                .WithMany(r => r.Notifications)
                .HasForeignKey(x => x.ReportId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
